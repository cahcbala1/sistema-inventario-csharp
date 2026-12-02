namespace Inventario.Presentacion.Utilidades;

/// <summary>
/// Configuración común para todos los DataGridView del sistema.
/// </summary>
public static class EstiloGrid
{
    public static readonly Color ColorEncabezado = Color.FromArgb(31, 78, 121);
    public static readonly Color ColorAlterno = Color.FromArgb(235, 242, 250);

    public static void Aplicar(DataGridView grid)
    {
        grid.AutoGenerateColumns = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 30;
        grid.ColumnHeadersDefaultCellStyle.BackColor = ColorEncabezado;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorEncabezado;
        grid.AlternatingRowsDefaultCellStyle.BackColor = ColorAlterno;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
        grid.RowTemplate.Height = 26;
    }

    /// <summary>Agrega una columna de texto enlazada a una propiedad.</summary>
    public static DataGridViewTextBoxColumn Columna(DataGridView grid, string propiedad, string encabezado,
        int pesoAncho = 100, string? formato = null, bool derecha = false, bool visible = true)
    {
        var col = new DataGridViewTextBoxColumn
        {
            Name = "col" + propiedad,
            DataPropertyName = propiedad,
            HeaderText = encabezado,
            FillWeight = pesoAncho,
            Visible = visible,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (formato is not null) col.DefaultCellStyle.Format = formato;
        if (derecha) col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        grid.Columns.Add(col);
        return col;
    }

    /// <summary>Agrega una columna de casilla de verificación enlazada a una propiedad.</summary>
    public static void ColumnaCheck(DataGridView grid, string propiedad, string encabezado, int pesoAncho = 40)
    {
        grid.Columns.Add(new DataGridViewCheckBoxColumn
        {
            Name = "col" + propiedad,
            DataPropertyName = propiedad,
            HeaderText = encabezado,
            FillWeight = pesoAncho
        });
    }
}
