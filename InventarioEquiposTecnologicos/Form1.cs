using InventarioEquiposTecnologicos.Clases;

namespace InventarioEquiposTecnologicos;

public partial class Form1 : Form
{
    private string modo = "N";
    private string codigoEditado = "";

    public Form1()
    {
        InitializeComponent();
        NuevoRegistro();
        RefrescarTabla();
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        NuevoRegistro();
    }

    private void btnSalir_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void txtBuscar_TextChanged(object? sender, EventArgs e)
    {
        RefrescarTabla();
    }

    private void dgvEquipos_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) EditarSeleccionado();
    }

    private void btnEditar_Click(object? sender, EventArgs e)
    {
        EditarSeleccionado();
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (!ValidarFormulario()) return;

        if (modo == "N")
        {
            bool codigoRepetido = Database.Equipos.Any(equipo =>
                equipo.Codigo.Equals(txtCodigo.Text.Trim(), StringComparison.OrdinalIgnoreCase));

            if (codigoRepetido)
            {
                MostrarError("Ya existe un equipo con ese código.", txtCodigo);
                return;
            }

            EquipoTecnologico nuevo = new(
                txtCodigo.Text.Trim(),
                txtNombre.Text.Trim(),
                cmbCategoria.Text,
                txtMarca.Text.Trim(),
                txtModelo.Text.Trim(),
                txtSerie.Text.Trim(),
                dtpCompra.Value.Date,
                cmbEstado.Text,
                txtUbicacion.Text.Trim(),
                txtResponsable.Text.Trim(),
                txtProveedor.Text.Trim(),
                nudCosto.Value,
                (int)nudVidaUtil.Value,
                chkMantenimiento.Checked,
                txtObservaciones.Text.Trim());

            Database.Equipos.Add(nuevo);
            MessageBox.Show("Equipo registrado correctamente.", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            EquipoTecnologico? equipo = Database.Equipos.Find(x => x.Codigo == codigoEditado);

            if (equipo is null)
            {
                MessageBox.Show("No se encontró el equipo.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            equipo.Actualizar(
                txtNombre.Text.Trim(),
                cmbCategoria.Text,
                txtMarca.Text.Trim(),
                txtModelo.Text.Trim(),
                txtSerie.Text.Trim(),
                dtpCompra.Value.Date,
                cmbEstado.Text,
                txtUbicacion.Text.Trim(),
                txtResponsable.Text.Trim(),
                txtProveedor.Text.Trim(),
                nudCosto.Value,
                (int)nudVidaUtil.Value,
                chkMantenimiento.Checked,
                txtObservaciones.Text.Trim());

            MessageBox.Show("Equipo actualizado correctamente.", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        RefrescarTabla();
        NuevoRegistro();
    }

    private void btnEliminar_Click(object? sender, EventArgs e)
    {
        EquipoTecnologico? equipo = ObtenerSeleccionado();
        if (equipo is null)
        {
            MessageBox.Show("Seleccione un equipo de la tabla.", "Aviso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult respuesta = MessageBox.Show(
            $"¿Desea eliminar el equipo {equipo.Nombre}?",
            "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (respuesta != DialogResult.Yes) return;

        Database.Equipos.Remove(equipo);
        RefrescarTabla();
        NuevoRegistro();
        MessageBox.Show("Equipo eliminado correctamente.");
    }

    private bool ValidarFormulario()
    {
        if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            return MostrarError("Ingrese el código.", txtCodigo);
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
            return MostrarError("Ingrese el nombre.", txtNombre);
        if (cmbCategoria.SelectedIndex < 0)
            return MostrarError("Seleccione la categoría.", cmbCategoria);
        if (string.IsNullOrWhiteSpace(txtMarca.Text))
            return MostrarError("Ingrese la marca.", txtMarca);
        if (string.IsNullOrWhiteSpace(txtSerie.Text))
            return MostrarError("Ingrese el número de serie.", txtSerie);
        if (cmbEstado.SelectedIndex < 0)
            return MostrarError("Seleccione el estado.", cmbEstado);
        if (string.IsNullOrWhiteSpace(txtUbicacion.Text))
            return MostrarError("Ingrese la ubicación.", txtUbicacion);
        if (string.IsNullOrWhiteSpace(txtResponsable.Text))
            return MostrarError("Ingrese el responsable.", txtResponsable);
        if (string.IsNullOrWhiteSpace(txtProveedor.Text))
            return MostrarError("Ingrese el proveedor.", txtProveedor);
        if (nudCosto.Value <= 0)
            return MostrarError("El costo debe ser mayor que cero.", nudCosto);

        return true;
    }

    private static bool MostrarError(string mensaje, Control control)
    {
        MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        control.Focus();
        return false;
    }

    private void NuevoRegistro()
    {
        modo = "N";
        codigoEditado = "";
        lblModo.Text = "NUEVO REGISTRO";
        btnGuardar.Text = "Guardar equipo";
        txtCodigo.Enabled = true;
        txtCodigo.Clear();
        txtNombre.Clear();
        cmbCategoria.SelectedIndex = -1;
        txtMarca.Clear();
        txtModelo.Clear();
        txtSerie.Clear();
        dtpCompra.Value = DateTime.Today;
        cmbEstado.SelectedIndex = 1;
        txtUbicacion.Clear();
        txtResponsable.Clear();
        txtProveedor.Clear();
        nudCosto.Value = 0;
        nudVidaUtil.Value = 36;
        chkMantenimiento.Checked = false;
        txtObservaciones.Clear();
        txtCodigo.Focus();
    }

    private EquipoTecnologico? ObtenerSeleccionado()
    {
        return dgvEquipos.CurrentRow?.DataBoundItem as EquipoTecnologico;
    }

    private void EditarSeleccionado()
    {
        EquipoTecnologico? equipo = ObtenerSeleccionado();
        if (equipo is null)
        {
            MessageBox.Show("Seleccione un equipo de la tabla.", "Aviso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        modo = "A";
        codigoEditado = equipo.Codigo;
        lblModo.Text = "EDITANDO: " + equipo.Codigo;
        btnGuardar.Text = "Actualizar equipo";
        txtCodigo.Text = equipo.Codigo;
        txtCodigo.Enabled = false;
        txtNombre.Text = equipo.Nombre;
        cmbCategoria.SelectedItem = equipo.Categoria;
        txtMarca.Text = equipo.Marca;
        txtModelo.Text = equipo.Modelo;
        txtSerie.Text = equipo.NumeroSerie;
        dtpCompra.Value = equipo.FechaCompra;
        cmbEstado.SelectedItem = equipo.Estado;
        txtUbicacion.Text = equipo.Ubicacion;
        txtResponsable.Text = equipo.Responsable;
        txtProveedor.Text = equipo.Proveedor;
        nudCosto.Value = equipo.Costo;
        nudVidaUtil.Value = equipo.VidaUtilMeses;
        chkMantenimiento.Checked = equipo.RequiereMantenimiento;
        txtObservaciones.Text = equipo.Observaciones;
    }

    private void RefrescarTabla()
    {
        string filtro = txtBuscar.Text.Trim();

        List<EquipoTecnologico> resultado = Database.Equipos
            .Where(equipo => filtro == "" ||
                equipo.Codigo.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                equipo.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                equipo.Marca.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                equipo.Categoria.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                equipo.Responsable.Contains(filtro, StringComparison.OrdinalIgnoreCase))
            .OrderBy(equipo => equipo.Nombre)
            .ToList();

        dgvEquipos.DataSource = null;
        dgvEquipos.DataSource = resultado;
        lblTotal.Text = $"Registros: {resultado.Count}   |   Valor: {resultado.Sum(x => x.Costo):C2}";
    }
}
