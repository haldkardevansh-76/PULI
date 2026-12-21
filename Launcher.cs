using System;
using System.IO;
using System.Windows.Forms;
using System.Diagnostics;

namespace PuliLauncher
{
    public class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                string tempPath = Path.Combine(Path.GetTempPath(), "PuliGame_" + Guid.NewGuid().ToString().Substring(0,8));
                Directory.CreateDirectory(tempPath);
                string htmlPath = Path.Combine(tempPath, "index.html");
                
                // The HTML content is embedded as a resource
                string htmlContent = "";
                using (Stream stream = typeof(Program).Assembly.GetManifestResourceStream("PuliLauncher.index.html"))
                {
                    if (stream == null) {
                        MessageBox.Show("Error: Embedded game not found.");
                        return;
                    }
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        htmlContent = reader.ReadToEnd();
                    }
                }
                
                File.WriteAllText(htmlPath, htmlContent);
                Process.Start(new ProcessStartInfo(htmlPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error launching PULI: " + ex.Message);
            }
        }
    }
}
