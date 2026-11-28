---
tags: [hasta-el-ultimo-barrio, personaje]
rol: NPC
estado: diseño
---
# Habitantes del pueblo

![Habitantes del pueblo](../Referencias/Habitantes.png)

![Vistas de los habitantes](../Referencias/Habitantes_vistas.png)

Animales andinos antropomorfos. Aparecen poco, así que **su ropa y su objeto deben explicar qué hacen** sin necesidad de diálogo.

| Personaje | Rasgos | Objeto | Niveles | Altura |
|---|---|---|---|---|
| **Doña Antuca**, alpaca vecina | Lana crema, chompa roja, falda mostaza | Vasija | Apertura, 7, 11, 12, cierre | ~1,4 m |
| **Don Atoq**, zorro comerciante | Camisa marrón, delantal verde oliva | Caja de productos | 5, 10 (radio), 12 | ~1,2 m |
| **Quwi**, cuy del centro de salud | Uniforme azul, chaleco crema con bolsillos | Botiquín naranja | 6, 10 (radio), 12 | ~1,0 m |
| **Mama Wayra**, alpaca del refugio | Variante: lana gris, poncho morado apagado, pañuelo | Cucharón | 8, 12 | ~1,4 m |
| **Chaska, Tito y Uma**, crías | Alpaca a escala 0,55 con chullos | — | 5 (fondo), 8, 12 | ~0,8 m |
| **Tayta Rumi**, vizcacha anciana | Pelaje `#A9A29C`, chalina ocre | Bastón de llave de tubo | 9, 10 (radio), 11 (radio), 12 | ~1,1 m |
| Vecinos de relleno | Cambios de color del atlas | — | 5, 9, 12 | — |

## Voz

Sin doblaje: cada personaje tiene un **balbuceo** propio (3-5 sonidos cortos con tono aleatorio ±10 %) y globos de máximo **2 líneas y 70 caracteres por línea** ([Interfaz y textos](../05_Sistemas/Interfaz_y_textos.md)).

## Modelo y animación

- **Rig:** el mismo esqueleto que la vizcacha, para compartir animaciones ([Illari](Illari_vizcacha.md))
- **Animaciones mínimas:** Idle, Saludar, Girar (válvula del nivel 12). Antuca: además *llenar vasija* y *sentada*
- Pendientes y prioridades: [Assets pendientes](../06_Unity/Assets_pendientes.md)

## Doña Antuca · alpaca vecina (barrio de la Ladera)

- 62 años, teje caminando, baja dos veces al día a la plaza con su **vasija** de barro. Paciente hasta que deja de serlo.
- **Aparece:** apertura, 7, 11 (fondo), 12 y cierre.
- **Líneas:** "Tres gotas. Ayer fueron cinco." · "Yo no reclamo, mijita. Yo bajo." · (nivel 12) "Hoy sí reclamo."
- **En la válvula (12):** gira **lenta y segura**. Deriva 0.

## Don Atoq · zorro comerciante (mercado)

- Habla rápido, vende más rápido, cierra de golpe. No es egoísta por maldad: si la verdura se seca, no come su familia.
- **Aparece:** 5, 6 (carro), 10 (pide agua por radio), 12.
- **Líneas:** "¡Fresquito, fresquito! Bueno… tibio." · "¿Derivación? ¿Qué derivación? Ah, *esa* derivación." · (12) "La cerré de golpe. No sabía que se podía… oír tan lejos."
- **En la válvula (12):** gira **rápido**: si le pides un cambio grande, genera ariete. Hay que pedírselo en dos pasos.

## Quwi · cuy encargada del centro de salud

- Diminuta, precisa, mandona con cariño. Lleva botiquín naranja y reloj.
- **Aparece:** 6, 10 (radio), 12.
- **Líneas:** "Sin agua no puedo esterilizar el instrumental." · "Tienes cuatro minutos. Yo tengo tres." · "Respira. Ahora corre."
- **En la válvula (12):** **exacta**: coloca la apertura pedida sin error.

## Mama Wayra y las crías · Refugio

- **Mama Wayra:** alpaca adulta (variante de color: lana gris, poncho morado apagado `#6B4A6E`, pañuelo). Cocina para 40. Voz grave.
- **Crías:** Chaska (valiente), Tito (miedoso) y **Uma** (pregunta todo). Son la alpaca a escala 0,55 con chullos de colores apagados.
- **Aparecen:** 8, 12; Chaska y Tito cuentan la leyenda en el 5.
- **Líneas:** Uma: "¿El toro toma agua o la trae?" · Tito: "Yo no tengo miedo. Es mi panza." · Wayra: "Aquí comen todos. Aunque sea poco. Pero todos."
- **En la válvula (12):** Wayra gira **por turnos**, con las crías empujando el volante: tarda el doble pero amortigua el ariete.

## Tayta Rumi · el técnico jubilado (barrio del Puente)

- Vizcacha anciana: **mismo modelo y rig** que Illari, pelaje `#A9A29C`, sin casco, chalina ocre, bastón hecho con una llave de tubo. Animaciones a 0,75×.
- **Aparece:** 9, 11 (silueta), 12.
- **Líneas:** "El agua no se empuja, se reparte." · "Al toro no se le cierra la puerta. Se le abre un corral." · "Cuarenta años cuidé tubos. Debí cuidar el Escarbo."
- **En la válvula (12):** opera la **cámara de aire** con Illari.

## Vecinos de relleno

Variantes por cambio de color del atlas, sin diálogo: 2 alpacas, 2 zorros, 2 cuyes. Se usan en 5, 9, 12. Comportamientos: `Idle`, `Saludar`, `Celebrar`. Si Illari saluda (T), **devuelven el saludo** (siempre; es gratis y encanta).

## Relaciones que cambian con el juego

| Antes | Después |
|---|---|
| Atoq ↔ Antuca se echan la culpa | Él le guarda verdura; ella le guarda agua |
| Quwi no presta nada desde la manguera | Comparte la reserva |
| Rumi ↔ Illari: maestro decepcionado | Le devuelve el lápiz |
| Crías ↔ Toro: miedo | Le ponen nombre: "Torito" |
