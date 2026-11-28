// Argolla para agarrarse mientras la corriente está fuerte.
public class Argolla : Interactuable
{
    IllariController quien;

    public override string Aviso => quien != null ? "Soltarse" : "Agarrarse";

    public override void Interactuar(IllariController q)
    {
        if (quien != null) { quien.Anclada = false; quien = null; return; }
        quien = q;
        q.Anclada = true;
    }

    protected override void Update()
    {
        base.Update();
        if (quien != null && !quien.Anclada) quien = null;
    }
}
