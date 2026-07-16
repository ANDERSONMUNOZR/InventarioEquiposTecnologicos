namespace InventarioEquiposTecnologicos.Clases;

public class EquipoTecnologico
{
    // EXACTAMENTE 15 CAMPOS
    private string codigo;
    private string nombre;
    private string categoria;
    private string marca;
    private string modelo;
    private string numeroSerie;
    private DateTime fechaCompra;
    private string estado;
    private string ubicacion;
    private string responsable;
    private string proveedor;
    private decimal costo;
    private int vidaUtilMeses;
    private bool requiereMantenimiento;
    private string observaciones;

    public EquipoTecnologico(
        string codigo,
        string nombre,
        string categoria,
        string marca,
        string modelo,
        string numeroSerie,
        DateTime fechaCompra,
        string estado,
        string ubicacion,
        string responsable,
        string proveedor,
        decimal costo,
        int vidaUtilMeses,
        bool requiereMantenimiento,
        string observaciones)
    {
        this.codigo = codigo;
        this.nombre = nombre;
        this.categoria = categoria;
        this.marca = marca;
        this.modelo = modelo;
        this.numeroSerie = numeroSerie;
        this.fechaCompra = fechaCompra;
        this.estado = estado;
        this.ubicacion = ubicacion;
        this.responsable = responsable;
        this.proveedor = proveedor;
        this.costo = costo;
        this.vidaUtilMeses = vidaUtilMeses;
        this.requiereMantenimiento = requiereMantenimiento;
        this.observaciones = observaciones;
    }

    public void Actualizar(
        string nombre,
        string categoria,
        string marca,
        string modelo,
        string numeroSerie,
        DateTime fechaCompra,
        string estado,
        string ubicacion,
        string responsable,
        string proveedor,
        decimal costo,
        int vidaUtilMeses,
        bool requiereMantenimiento,
        string observaciones)
    {
        this.nombre = nombre;
        this.categoria = categoria;
        this.marca = marca;
        this.modelo = modelo;
        this.numeroSerie = numeroSerie;
        this.fechaCompra = fechaCompra;
        this.estado = estado;
        this.ubicacion = ubicacion;
        this.responsable = responsable;
        this.proveedor = proveedor;
        this.costo = costo;
        this.vidaUtilMeses = vidaUtilMeses;
        this.requiereMantenimiento = requiereMantenimiento;
        this.observaciones = observaciones;
    }

    public string Codigo => codigo;
    public string Nombre => nombre;
    public string Categoria => categoria;
    public string Marca => marca;
    public string Modelo => modelo;
    public string NumeroSerie => numeroSerie;
    public DateTime FechaCompra => fechaCompra;
    public string Estado => estado;
    public string Ubicacion => ubicacion;
    public string Responsable => responsable;
    public string Proveedor => proveedor;
    public decimal Costo => costo;
    public int VidaUtilMeses => vidaUtilMeses;
    public bool RequiereMantenimiento => requiereMantenimiento;
    public string Observaciones => observaciones;
}