using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace AnalizadorGUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            dgvTokens.Columns.Add("Tipo", "Tipo");
            dgvTokens.Columns.Add("Lexema", "Lexema");
            dgvTokens.Columns.Add("Linea", "Línea");
        }

        private void btnAnalizar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text;

            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show("Por favor, escribe o abre un código fuente para analizar.",
                                "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tempFile = Path.GetTempFileName();
            File.WriteAllText(tempFile, codigo, Encoding.UTF8);

            try
            {
                string lexerPath = Path.Combine(Application.StartupPath, "lexer.exe");

                if (!File.Exists(lexerPath))
                {
                    MessageBox.Show("No se encontró 'lexer.exe'. Copia el archivo a la carpeta del proyecto.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = lexerPath,
                    Arguments = $"\"{tempFile}\"",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8
                };

                Process proc = Process.Start(psi);
                string output = proc.StandardOutput.ReadToEnd();
                proc.WaitForExit();

                dgvTokens.Rows.Clear();
                int errores = 0;

                foreach (string rawLine in output.Split('\n'))
                {
                    string line = rawLine.Trim();
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    try
                    {
                        string json = line;

                        json = json.Replace("\"\"", "\"");

                        var token = JsonSerializer.Deserialize<Token>(json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                        if (token != null)
                        {
                            dgvTokens.Rows.Add(token.Type, token.Lexeme, token.Line);
                            if (token.Type == "ERROR") errores++;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error procesando línea: {line} - {ex.Message}");
                    }
                }

                lblEstado.ForeColor = errores > 0 ? System.Drawing.Color.Red : System.Drawing.Color.Green;
                lblEstado.Text = $"Tokens detectados: {dgvTokens.Rows.Count} | Errores: {errores}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar lexer.exe:\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                File.Delete(tempFile);
            }
        }

        public class Token
        {
            public string Type { get; set; }
            public string Lexeme { get; set; }
            public int Line { get; set; }
        }
    }
}
