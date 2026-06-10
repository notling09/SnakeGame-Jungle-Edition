using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SnakeGame_JungleEdition_
{
    // Das ist das Startmenü-Fenster, das zuerst angezeigt wird
    public partial class StartMenuForm : Form
    {
        // Das ist der Konstruktor und wird automatisch aufgerufen, wenn das Fenster geöffnet wird
        public StartMenuForm()
        {
            InitializeComponent(); // Das lädt alle Steuerelemente
        }

        // Diese Methode wird aufgerufen, wenn das Ready-Button gedrückt wird
        private void btnReady_Click(object sender, EventArgs e)
        {
            GameForm game = new GameForm(); 
            game.Show(); 
            this.Hide(); 
        }

        // die Methode wird aufgerufen, wenn der Hilfe-Button gedrückt wird
        private void btnHilfe_Click(object sender, EventArgs e)
        {
            HilfeForm game = new HilfeForm(); 
            game.Show(); 
            this.Hide(); 
        }

        // Diese Methode wird aufgerufen, wenn der Button zum Beenden gedrückt wird
        private void beenden_btn_Click(object sender, EventArgs e)
        {
            Application.Exit(); 
        }
    }
}
