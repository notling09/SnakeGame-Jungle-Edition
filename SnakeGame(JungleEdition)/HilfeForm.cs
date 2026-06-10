using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SnakeGame_JungleEdition_
{
    // Das ist die Hilfeseite, wo man schauen kann, wie das Spiel funktioniert unf für Einstellungen
    public partial class HilfeForm : Form
    {
        // Diese Variable merkt sich, ob die Geschwindigkeit im Spiel schneller wird
        public static bool SpeedIncreaseEnabled { get; private set; } = true;

        // Das ist wieder der Konstruktor, der aufgerufen wird, wenn das Hilfe Fenster geöffnet wird
        public HilfeForm()
        {
            InitializeComponent(); 
        }

        // Diese Methode wird ausgeführt, wenn man auf zurück zum Start geht
        private void btnZurueckStart_Click(object sender, EventArgs e)
        {
            StartMenuForm game = new StartMenuForm(); 
            game.Show(); 
            this.Hide();
        }

        // Wird ausgeführt, wenn sich der Zustand der Checkbox ändert z. B. wenn es angeklickt oder abgewählt wurde
        private void speedUpCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            SpeedIncreaseEnabled = speedUpCheckBox.Checked;
        }
    }
}
