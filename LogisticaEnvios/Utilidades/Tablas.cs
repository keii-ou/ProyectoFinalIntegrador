using System.Windows.Forms;

namespace LogisticaEnvios.Utilidades
{
    public static class Tablas
    {
        // Los guiones bajos de los nombres de propiedad se muestran como espacios en el encabezado
        public static void Enlazar(DataGridView tabla, object origen)
        {
            tabla.DataSource = null;
            tabla.DataSource = origen;
            foreach (DataGridViewColumn columna in tabla.Columns)
                columna.HeaderText = columna.HeaderText.Replace('_', ' ');
            tabla.ClearSelection();
        }
    }
}
