using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HastaElUltimoBarrio.Dominio;
using NUnit.Framework;
using UnityEngine;

namespace HastaElUltimoBarrio.Tests.EditMode
{
    public class GrafoHidraulicoTests
    {
        [Test]
        public void BFS_ValvulaCerrada_DesconectaSectorYCaudalCero()
        {
            var red = GrafoHidraulico.CrearRedArequipaCincoSectores();
            red.FijarApertura("V5_Ladera", 0f);

            var res = red.Evaluar(100f);
            var ladera = res.Sectores.First(s => s.Id == "S5_Ladera");

            Assert.IsFalse(ladera.Conectado);
            Assert.AreEqual(0f, ladera.CaudalActual, 1e-4f);
            Assert.AreEqual(4, res.SectoresConectados);
            Assert.IsFalse(res.TodosAbastecidos);
        }

        [Test]
        public void BFS_FugaActiva_PenalizaCaudalYAlCerrarValvulaRecuperaTotal()
        {
            var red = GrafoHidraulico.CrearRedArequipaCincoSectores(incluirRamalFugaAislable: true);

            var conFuga = red.Evaluar(100f, proporcionPerdidaFuga: 0.45f);
            Assert.IsTrue(conFuga.FugaActivaDetectada);
            Assert.AreEqual(45f, conFuga.PerdidaPorFuga, 1e-3f);
            Assert.AreEqual(55f, conFuga.CaudalUtil, 1e-3f);
            Assert.IsFalse(conFuga.TodosAbastecidos);

            red.FijarApertura("V_AislamientoFuga", 0f);
            var aislada = red.Evaluar(100f, proporcionPerdidaFuga: 0.45f);
            Assert.IsFalse(aislada.FugaActivaDetectada);
            Assert.AreEqual(0f, aislada.PerdidaPorFuga, 1e-3f);
            Assert.AreEqual(100f, aislada.CaudalUtil, 1e-3f);
        }

        [Test]
        public void ConservacionDeMasa_SumaCaudalesMasFugaIgualACaudalFuente()
        {
            var red = GrafoHidraulico.CrearRedArequipaCincoSectores(incluirRamalFugaAislable: true);
            red.FijarApertura("V1_Mercado", 0.35f);
            red.FijarApertura("V3_Salud", 0.65f);

            var res = red.Evaluar(100f, proporcionPerdidaFuga: 0.40f);
            float sumaSectores = res.Sectores.Sum(s => s.CaudalActual);

            Assert.AreEqual(100f, sumaSectores + res.PerdidaPorFuga, 1e-3f);
        }

        [Test]
        public void DilemaAltitudinal_TodasAbiertasAlCien_DejaLaderaBajoElMinimo()
        {
            var red = GrafoHidraulico.CrearRedArequipaCincoSectores();
            var res = red.Evaluar(100f);

            var mercado = res.Sectores.First(s => s.Id == "S1_Mercado");
            var ladera = res.Sectores.First(s => s.Id == "S5_Ladera");

            Assert.Greater(mercado.CaudalActual, mercado.DemandaMinima);
            Assert.Less(ladera.CaudalActual, ladera.DemandaMinima);
            Assert.IsFalse(ladera.Abastecido);
            Assert.IsFalse(res.TodosAbastecidos);
        }

        [Test]
        public void OptimizadorJain_CincoSectores_CumpleTodosLosMinimosConAltaEquidad()
        {
            var red = GrafoHidraulico.CrearRedArequipaCincoSectores(incluirRamalFugaAislable: true);
            var antes = red.CapturarAperturas();

            var solucion = OptimizadorEquidadJain.CalcularOptimo(red, 100f, pasoValvula: 0.05f);
            var despues = red.CapturarAperturas();

            Assert.IsNotNull(solucion.ResultadoOptimo);
            Assert.IsFalse(solucion.ResultadoOptimo.FugaActivaDetectada);
            Assert.IsTrue(solucion.ResultadoOptimo.TodosAbastecidos);
            Assert.GreaterOrEqual(solucion.ResultadoOptimo.IndiceEquidadJain, 0.98f);
            Assert.AreEqual(0f, solucion.AperturasOptimas["V_AislamientoFuga"], 1e-4f);
            CollectionAssert.AreEquivalent(antes, despues);
        }

        [Test]
        public void SimularQuePasariaSi_NoMutaEstadoConfirmadoDelGrafo()
        {
            var red = GrafoHidraulico.CrearRedArequipaCincoSectores();
            var propuesta = new Dictionary<string, float>
            {
                { "V1_Mercado", 0.30f },
                { "V5_Ladera", 1.00f }
            };

            var simulado = red.SimularQuePasariaSi(100f, propuesta);
            var original = red.Evaluar(100f);

            Assert.AreEqual(1f, red.ObtenerArista("V1_Mercado").Apertura, 1e-4f);
            Assert.AreNotEqual(
                simulado.Sectores.First(s => s.Id == "S5_Ladera").CaudalActual,
                original.Sectores.First(s => s.Id == "S5_Ladera").CaudalActual);
        }

        [Test]
        public void ReglaEnergia_AcumulaSobranteSobreBaseSinNegativos()
        {
            Assert.AreEqual(13.5f, CalculadorReglasCurso.CalcularEnergiaInicial(10f, 3.5f), 1e-4f);
            Assert.AreEqual(10f, CalculadorReglasCurso.CalcularEnergiaInicial(10f, -2f), 1e-4f);
        }

        [Test]
        public void ReglaPuntajeYChoques_DescuentaVeinteYReiniciaEnQuintoChoque()
        {
            int puntaje = 100;
            int choques = 0;

            for (int i = 1; i <= 4; i++)
            {
                puntaje = CalculadorReglasCurso.CalcularPuntajeTrasChoque(
                    puntaje, 20, choques, 5, out choques, out bool reiniciar);
                Assert.AreEqual(100 - i * 20, puntaje);
                Assert.IsFalse(reiniciar);
            }

            puntaje = CalculadorReglasCurso.CalcularPuntajeTrasChoque(
                puntaje, 20, choques, 5, out choques, out bool reiniciarQuinto);

            Assert.AreEqual(5, choques);
            Assert.AreEqual(0, puntaje);
            Assert.IsTrue(reiniciarQuinto);
        }

        [Test]
        public void TelemetryService_SerializaYDeserializaSesionCompletaJson()
        {
            var telemetria = new TelemetryService(guardarAutoEnDisco: false);
            telemetria.IniciarSesion("P01");
            telemetria.IniciarNivel("LVL_09_PlazaControlEquidad", 12.4f);
            telemetria.RegistrarChoque(new Vector3(14.5f, 2.2f, 0f), 18.7f);
            telemetria.RegistrarConsultaSimulador();
            telemetria.RegistrarConsultaSimulador();
            telemetria.RegistrarResultadoHidraulico(2, 0.96f, 0.99f, true, new[] { 0.3f, 0.45f, 0.65f, 0.8f, 1.0f });
            telemetria.FinalizarNivel(true, 64.2f, 4.1f, 80, 1, "Completado");

            string json = telemetria.ExportarJson(false);
            var restaurado = TelemetryService.DesdeJson(json);

            Assert.IsNotNull(restaurado);
            Assert.AreEqual("P01", restaurado.sessionId);
            Assert.AreEqual(1, restaurado.niveles.Count);
            Assert.AreEqual("LVL_09_PlazaControlEquidad", restaurado.niveles[0].escena);
            Assert.AreEqual(2, restaurado.niveles[0].consultasSimulador);
            Assert.AreEqual(1, restaurado.niveles[0].puntosChoque.Count);
            Assert.AreEqual(14.5f, restaurado.niveles[0].puntosChoque[0].x, 1e-3f);
            Assert.AreEqual(0.96f, restaurado.niveles[0].indiceJainJugador, 1e-3f);
            Assert.IsTrue(restaurado.niveles[0].equidadLograda);
        }

        [Test]
        public void OptimizadorJain_NoFallaConCaudalNulo()
        {
            var red = GrafoHidraulico.CrearRedArequipaCincoSectores();
            var sol = OptimizadorEquidadJain.CalcularOptimo(red, 0f);

            Assert.IsNotNull(sol.ResultadoOptimo);
            Assert.IsFalse(sol.ResultadoOptimo.TodosAbastecidos);
            Assert.AreEqual(0f, sol.ResultadoOptimo.IndiceEquidadJain, 1e-4f);
        }

        [Test]
        public void VerificacionExhaustiva_Espacio20aLa5_CoincideConOptimizadorYMuestraLimiteDeJain()
        {
            float[] resBase = { 1.00f, 1.35f, 1.80f, 2.30f, 3.40f };
            float[] demMin = { 18f, 16f, 20f, 15f, 17f };
            const float troncal = 0.05f;
            const float qUtil = 100f;

            var g = new float[20, 5];
            for (int k = 0; k < 20; k++)
            {
                float a = (k + 1) * 0.05f;
                for (int i = 0; i < 5; i++)
                    g[k, i] = 1f / (troncal + resBase[i] / a);
            }

            int total = 0;
            int factibles = 0;
            float mejorJ = 0f;
            float minFactibleJ = 2f;
            float maxNoFactibleJ = 0f;
            int[] mejorIdx = new int[5];

            for (int i0 = 0; i0 < 20; i0++)
            for (int i1 = 0; i1 < 20; i1++)
            for (int i2 = 0; i2 < 20; i2++)
            for (int i3 = 0; i3 < 20; i3++)
            for (int i4 = 0; i4 < 20; i4++)
            {
                total++;
                float g0 = g[i0, 0], g1 = g[i1, 1], g2 = g[i2, 2], g3 = g[i3, 3], g4 = g[i4, 4];
                float sumG = g0 + g1 + g2 + g3 + g4;

                float q0 = qUtil * (g0 / sumG);
                float q1 = qUtil * (g1 / sumG);
                float q2 = qUtil * (g2 / sumG);
                float q3 = qUtil * (g3 / sumG);
                float q4 = qUtil * (g4 / sumG);

                bool ok = (q0 + 1e-3f >= demMin[0])
                       && (q1 + 1e-3f >= demMin[1])
                       && (q2 + 1e-3f >= demMin[2])
                       && (q3 + 1e-3f >= demMin[3])
                       && (q4 + 1e-3f >= demMin[4]);

                double x0 = q0 / demMin[0];
                double x1 = q1 / demMin[1];
                double x2 = q2 / demMin[2];
                double x3 = q3 / demMin[3];
                double x4 = q4 / demMin[4];

                double sx = x0 + x1 + x2 + x3 + x4;
                double sx2 = x0 * x0 + x1 * x1 + x2 * x2 + x3 * x3 + x4 * x4;
                float j = (float)((sx * sx) / (5.0 * sx2));

                if (ok)
                {
                    factibles++;
                    if (j > mejorJ)
                    {
                        mejorJ = j;
                        mejorIdx[0] = i0; mejorIdx[1] = i1; mejorIdx[2] = i2; mejorIdx[3] = i3; mejorIdx[4] = i4;
                    }
                    if (j < minFactibleJ) minFactibleJ = j;
                }
                else if (j > maxNoFactibleJ)
                {
                    maxNoFactibleJ = j;
                }
            }

            var red = GrafoHidraulico.CrearRedArequipaCincoSectores(incluirRamalFugaAislable: true);
            var solOpt = OptimizadorEquidadJain.CalcularOptimo(red, 100f, 0.05f);

            Assert.AreEqual(3200000, total);
            Assert.AreEqual(2026, factibles);
            Assert.AreEqual(0.30f, (mejorIdx[0] + 1) * 0.05f, 1e-4f);
            Assert.AreEqual(0.35f, (mejorIdx[1] + 1) * 0.05f, 1e-4f);
            Assert.AreEqual(0.60f, (mejorIdx[2] + 1) * 0.05f, 1e-4f);
            Assert.AreEqual(0.55f, (mejorIdx[3] + 1) * 0.05f, 1e-4f);
            Assert.AreEqual(0.95f, (mejorIdx[4] + 1) * 0.05f, 1e-4f);
            Assert.Less(Mathf.Abs(solOpt.ResultadoOptimo.IndiceEquidadJain - mejorJ), 1e-4f);
            Assert.Greater(maxNoFactibleJ, 0.994f);
            Assert.Less(minFactibleJ, 0.925f);
        }

        [Test]
        public void TelemetryService_SesionesConsecutivasEnDisco_NoSobrescribenArchivosPrevios()
        {
            string dirTemp = Path.Combine(Path.GetTempPath(), "HubTelemetryTest_" + Guid.NewGuid().ToString("N").Substring(0, 8));
            Directory.CreateDirectory(dirTemp);
            try
            {
                var t = new TelemetryService(guardarAutoEnDisco: true, rutaPersonalizada: dirTemp);
                t.IniciarSesion("S01");
                t.IniciarNivel("LVL_07_AislamientoFuga", 10f);
                t.FinalizarNivel(true, 15.2f, 6.5f, 100, 0, "Completado");
                string archivo1 = t.RutaArchivo;

                t.IniciarSesion("S02");
                t.IniciarNivel("LVL_09_PlazaControlEquidad", 16.5f);
                t.RegistrarResultadoHidraulico(1, 0.991f, 0.9998f, false, new[] { 1f, 1f, 1f, 1f, 1f });
                t.FinalizarNivel(false, 22.0f, 11.0f, 0, 5, "Demasiados choques");
                string archivo2 = t.RutaArchivo;

                Assert.AreNotEqual(archivo1, archivo2);
                Assert.IsTrue(File.Exists(archivo1));
                Assert.IsTrue(File.Exists(archivo2));

                var s1 = TelemetryService.DesdeJson(File.ReadAllText(archivo1));
                var s2 = TelemetryService.DesdeJson(File.ReadAllText(archivo2));
                Assert.AreEqual("S01", s1.sessionId);
                Assert.AreEqual("S02", s2.sessionId);
                Assert.AreEqual(0.991f, s2.niveles[0].indiceJainJugador, 1e-3f);
            }
            finally
            {
                if (Directory.Exists(dirTemp))
                    Directory.Delete(dirTemp, true);
            }
        }
    }
}
