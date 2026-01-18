using System;
using System.Drawing;
using System.Windows.Forms;
using System.Speech.Recognition;
using System.Diagnostics;
using System.Globalization;

namespace Practica_Veu_VOrtega
{
    public partial class Form1 : Form
    {
        private SpeechRecognitionEngine? _rec;
        private CultureInfo? _culture;

        public Form1()
        {
            InitializeComponent();
            Shown += Form1_Shown;
            FormClosing += Form1_FormClosing;
            btnStart.Click += (_, __) => StartRecognition();
            btnStop.Click += (_, __) => StopRecognition();
        }

        private void Form1_Shown(object? sender, EventArgs e)
        {
            try
            {
                // 1. Comprobar reconocedores instalados
                // Intentamos usar español si está disponible
                _culture = new CultureInfo("es-ES");
                
                bool cultureSupported = false;
                foreach (RecognizerInfo config in SpeechRecognitionEngine.InstalledRecognizers())
                {
                    if (config.Culture.Equals(_culture))
                    {
                        cultureSupported = true;
                        break;
                    }
                }

                if (!cultureSupported)
                {
                    Log("Advertencia: Cultura 'es-ES' no encontrada. Intentando usar cultura actual.", true);
                    _culture = CultureInfo.CurrentCulture;
                }

                _rec = new SpeechRecognitionEngine(_culture);

                // 2. Crear gramática de comandos
                Choices commands = new Choices();
                commands.Add(new string[] { 
                    "hola", 
                    "limpiar", 
                    "salir", 
                    "color rojo", 
                    "color verde", 
                    "color azul", 
                    "abrir bloc de notas", 
                    "abrir navegador" 
                });

                GrammarBuilder gb = new GrammarBuilder();
                gb.Culture = _culture;
                gb.Append(commands);

                Grammar g = new Grammar(gb);

                // 3. Cargar la gramática en el motor
                _rec.LoadGrammar(g);

                // 4. Configurar el micrófono como fuente
                _rec.SetInputToDefaultAudioDevice();
                _rec.SpeechRecognized += Rec_SpeechRecognized;

                Log($"Motor de reconocimiento inicializado ({_culture.Name}).");
                lblInfo.Text = "Motor listo. Pulsa Iniciar.";
                btnStop.Enabled = false;
            }
            catch (Exception ex)
            {
                Log($"Error al inicializar: {ex.Message}", true);
                MessageBox.Show("Error al inicializar el reconocimiento de voz. Asegúrate de tener un micrófono conectado y configurado.\n\nDetalle: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StartRecognition()
        {
            try
            {
                if (_rec != null)
                {
                    _rec.RecognizeAsync(RecognizeMode.Multiple);
                    Log("Escuchando...");
                    lblInfo.Text = "Escuchando...";
                    btnStart.Enabled = false;
                    btnStop.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Log($"Error al iniciar: {ex.Message}", true);
            }
        }

        private void StopRecognition()
        {
            try
            {
                if (_rec != null)
                {
                    _rec.RecognizeAsyncStop();
                    Log("Reconocimiento detenido.");
                    lblInfo.Text = "Detenido.";
                    btnStart.Enabled = true;
                    btnStop.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Log($"Error al detener: {ex.Message}", true);
            }
        }

        private void Rec_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            // Filtrar por confianza
            if (e.Result.Confidence < 0.6) 
            {
                Log($"Reconocido (baja confianza: {e.Result.Confidence:0.00}): {e.Result.Text}");
                return;
            }

            string text = e.Result.Text;
            float confidence = e.Result.Confidence;
            
            Log($"Reconocido ({confidence:0.00}): {text}");
            lblInfo.Text = $"Último: {text}";

            switch (text)
            {
                case "hola":
                    MessageBox.Show("¡Hola! Bienvenido a la aplicación de reconocimiento de voz.");
                    break;
                case "limpiar":
                    txtLog.Clear();
                    Log("Log limpiado.");
                    break;
                case "salir":
                    Close();
                    break;
                case "color rojo":
                    pnlColor.BackColor = Color.Red;
                    break;
                case "color verde":
                    pnlColor.BackColor = Color.Green;
                    break;
                case "color azul":
                    pnlColor.BackColor = Color.Blue;
                    break;
                case "abrir bloc de notas":
                    try { Process.Start("notepad.exe"); } catch (Exception ex) { Log("Error al abrir notepad: " + ex.Message, true); }
                    break;
                case "abrir navegador":
                    try { Process.Start(new ProcessStartInfo("https://es.wikipedia.org") { UseShellExecute = true }); } catch (Exception ex) { Log("Error al abrir navegador: " + ex.Message, true); }
                    break;
            }
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_rec != null)
            {
                _rec.Dispose();
            }
        }

        private void Log(string msg, bool isError = false)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => Log(msg, isError)));
                return;
            }
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\r\n");
        }
    }
}
