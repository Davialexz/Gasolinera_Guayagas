using System.Drawing;
using System.Windows.Forms;

namespace Gasolinera_Guayagas.Services
{
    public static class ThemeService
    {
        // 🎨 Colores corporativos
        public static Color AzulPrincipal => Color.FromArgb(0, 74, 173);
        public static Color AzulSecundario => Color.FromArgb(13, 110, 253);
        public static Color Verde => Color.FromArgb(25, 135, 84);
        public static Color Rojo => Color.FromArgb(220, 53, 69);
        public static Color GrisFondo => Color.FromArgb(248, 249, 250);
        public static Color GrisPanel => Color.White;

        // 🖋 Fuentes
        public static Font FuenteTitulo => new Font("Segoe UI", 14F, FontStyle.Bold);
        public static Font FuenteNormal => new Font("Segoe UI", 10F, FontStyle.Regular);
        public static Font FuenteNegrita => new Font("Segoe UI", 10F, FontStyle.Bold);

        // ============================
        // APLICAR TEMA A FORMULARIO
        // ============================
        public static void AplicarTema(Form form)
        {
            form.BackColor = GrisFondo;
            form.Font = FuenteNormal;

            foreach (Control c in form.Controls)
            {
                AplicarEstiloControl(c);
            }
        }

        private static void AplicarEstiloControl(Control control)
        {
            // 🔘 BOTONES
            if (control is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = AzulSecundario;
                btn.ForeColor = Color.White;
                btn.Font = FuenteNegrita;
                btn.Height = 38;
            }

            // 📄 TEXTBOX
            if (control is TextBox txt)
            {
                txt.BorderStyle = BorderStyle.FixedSingle;
            }

            // 📋 LISTBOX / COMBOBOX
            if (control is ListBox or ComboBox)
            {
                control.BackColor = Color.White;
            }

            // 🧾 LABEL
            if (control is Label lbl)
            {
                lbl.ForeColor = Color.FromArgb(33, 37, 41);
            }

            // 📦 PANEL
            if (control is Panel pnl)
            {
                pnl.BackColor = GrisPanel;
                pnl.Padding = new Padding(10);
            }

            // RECURSIVO
            foreach (Control hijo in control.Controls)
            {
                AplicarEstiloControl(hijo);
            }
        }
    }
}
