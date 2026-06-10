using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace SnakeGame_JungleEdition_
{
    // Das ist die Spielform, undd da ist das ganze Spiel
    public partial class GameForm : Form
    {
        private int score = 0;
        private Point direction = new Point(0, -1);

        // Timer für die Spielschleife, also wie oft das Spiel (gamepanel) aktualisiert wird
        private Timer gameTimer = new Timer();

        private List<Point> snake = new List<Point>
    {
        new Point(7, 5),
        new Point(7, 6),
        new Point(7, 7)
    };
        private Point mousePosition;
        private Image mouseImage = Image.FromFile("mouse.png");
        private Random rand = new Random();
        private SoundPlayer backgroundMusic;

        // Das ist der Konstruktor, und es wird aufgerufen, wenn das Spielfenster gestartet wird
        public GameForm()
        {
            InitializeComponent(); 

            this.KeyPreview = true;

            // Wenn eine Taste gedrückt wird, wird GameForm_KeyDown aufgerufen
            this.KeyDown += new KeyEventHandler(GameForm_KeyDown);

            gameTimer.Interval = 200;

            // Jedes Mal, wenn der Timer tickt, ruft es GameLoop auf
            gameTimer.Tick += new EventHandler(GameLoop);
            gameTimer.Start();

            backgroundMusic = new SoundPlayer("backgroundmusic.wav");
        }

        // Methode für die Tastendrücke für die Steuerung der Schlange
        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.W:
                case Keys.Up:
                    if (direction.Y == 0) direction = new Point(0, -1);
                    break;

                case Keys.S:
                case Keys.Down:
                    if (direction.Y == 0) direction = new Point(0, 1);
                    break;

                case Keys.A:
                case Keys.Left:
                    if (direction.X == 0) direction = new Point(-1, 0);
                    break;

                case Keys.D:
                case Keys.Right:
                    if (direction.X == 0) direction = new Point(1, 0);
                    break;
            }
        }

        // Haupt Spielablauf, der immer vom Timer aufgerufen wird
        private void GameLoop(object sender, EventArgs e)
        {
            if (snake.Count == 0) return;

            // Neue Position des Schlangenkopfs, wenn bewegt
            Point newHead = new Point(snake[0].X + direction.X, snake[0].Y + direction.Y);

            int maxX = 15;
            int maxY = 13;

            // Das prüft, ob die Schlange gegen die Wand stösst
            if (newHead.X < 0 || newHead.X >= maxX || newHead.Y < 0 || newHead.Y >= maxY)
            {
                GameOver();
                return;
            }

            // Kopf zur Schlange hinzufügen
            snake.Insert(0, newHead);

            if (newHead == mousePosition)
            {
                score++;
                scoreLabel.Text = "" + score.ToString();
                SpawnMouse(); 

                // Wenn die Einstellung aktiviert ist, wird das Spiel schneller
                if (HilfeForm.SpeedIncreaseEnabled && gameTimer.Interval > 100)
                {
                    gameTimer.Interval -= 5;
                }
            }
            else
            {
                // Wenn keine Maus gefressen wurde, dann wird das letztes Teil entfernt, sonst wird die Schlange undendlich lang, wenn sie sich bewegt
                snake.RemoveAt(snake.Count - 1);
            }

            if (snake.Skip(1).Any(segment => segment == newHead))
            {
                GameOver();
                return;
            }

            // Mit dem wird das ganze neu gezeichnet
            this.Invalidate();
        }

        // Diese Methode wird dann aufgerufen, wenn das Spiel geladen wird
        private void GameForm_Load(object sender, EventArgs e)
        {
            backgroundMusic = new SoundPlayer("backgroundmusic.wav");
            backgroundMusic.PlayLooping();

            gamePanel.Width = 450;
            gamePanel.Height = 450;
            gamePanel.BackColor = Color.Transparent;

            // Spielfeld wird zentriert
            gamePanel.Location = new Point((this.ClientSize.Width - gamePanel.Width) / 2 + 25,
                                           (this.ClientSize.Height - gamePanel.Height) / 2 + 90);

            SpawnMouse();
        }

        // Das setzt die Maus an eine neue, zufällige Stelle
        private void SpawnMouse()
        {
            int maxX = 15;
            int maxY = 13;

            Point newPoint;
            do
            {
                newPoint = new Point(rand.Next(0, maxX), rand.Next(0, maxY));
            }
            while (snake.Contains(newPoint)); 

            mousePosition = newPoint;
        }

        // Mit dem wird die Zeichenfläche verbessert, um Flackern zu verhindern
        public class DoubleBufferedPanel : Panel
        {
            public DoubleBufferedPanel()
            {
                this.DoubleBuffered = true;
                this.ResizeRedraw = true;
                this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                              ControlStyles.UserPaint |
                              ControlStyles.OptimizedDoubleBuffer, true);
                this.UpdateStyles();
            }
        }

        // Das tut das Spielfeld und die Schlange zeichnen
        private void gamePanel_Paint(object sender, PaintEventArgs e)
        {
            int cellSize = 26;
            int gridSizeY = 13;
            int gridSizeX = 15;
            int offset = 3;

            // Das zeichnet den Rahmen
            Rectangle border = new Rectangle(offset, offset, gridSizeX * cellSize, gridSizeY * cellSize);
            Pen borderPen = new Pen(Color.DarkGreen, 4);
            e.Graphics.DrawRectangle(borderPen, border);

            // Das zeichnet das Grid
            Pen gridPen = new Pen(Color.Gray, 1);
            for (int i = 1; i < gridSizeX; i++)
            {
                int x = offset + i * cellSize;
                e.Graphics.DrawLine(gridPen, x, offset, x, offset + gridSizeY * cellSize);
            }
            for (int i = 1; i < gridSizeY; i++)
            {
                int y = offset + i * cellSize;
                e.Graphics.DrawLine(gridPen, offset, y, offset + gridSizeX * cellSize, y);
            }

            // Da wird dei Schlange gezeichnet
            int tileSize = 26;
            Brush eyeBrush = new SolidBrush(Color.Red);
            Brush snakeBrush = new SolidBrush(Color.ForestGreen);

            foreach (Point segment in snake)
            {
                int x = segment.X * tileSize + 4;
                int y = segment.Y * tileSize + 4;

                e.Graphics.FillRectangle(snakeBrush, x, y, tileSize, tileSize); // Körper
                Pen segmentBorderPen = new Pen(Color.Black, 2);
                e.Graphics.DrawRectangle(segmentBorderPen, x, y, tileSize, tileSize); // Umrandung

                // Da werden die Augen für den Kopf gezeichnet
                if (segment.Equals(snake.First()))
                {
                    int eyeSize = 5;
                    int eyeOffsetX = 10;
                    int eyeOffsetY = 10;

                    e.Graphics.FillEllipse(eyeBrush, (segment.X * tileSize + eyeOffsetX), (segment.Y * tileSize + eyeOffsetY), eyeSize, eyeSize);
                    e.Graphics.FillEllipse(eyeBrush, (segment.X * tileSize + eyeOffsetX + 10), (segment.Y * tileSize + eyeOffsetY), eyeSize, eyeSize);
                }
            }

            // Nahrung, also maus wird gezeichnet
            int mouseSize = 26;
            e.Graphics.DrawImage(mouseImage, mousePosition.X * tileSize + 4, mousePosition.Y * tileSize + 4, mouseSize, mouseSize);
        }

        // Das wird aufgerufen, wenn das Spiel vorbei ist
        private void GameOver()
        {
            gameTimer.Stop(); 
            gameOverLabel.Visible = true;
            StartmenueButton.Visible = true;
            restartButton.Visible = true;
            backgroundMusic.Stop(); 
        }

        // Dieser Button ist für, wenn man zurück zum Startmenü möchte
        private void StartmenueButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            StartMenuForm startForm = new StartMenuForm();
            startForm.Show();
        }

        // Das ist, Wenn man das Spiel neustarten will
        private void restartButton_Click(object sender, EventArgs e)
        {
            // Schlange zurücksetzen
            snake = new List<Point>
        {
            new Point(7, 5),
            new Point(7, 6),
            new Point(7, 7)
        };

            direction = new Point(0, -1);
            score = 0;
            scoreLabel.Text = "0";
            SpawnMouse(); 

            gameTimer.Interval = 200;

            gameOverLabel.Visible = false;
            StartmenueButton.Visible = false;
            restartButton.Visible = false;

            backgroundMusic.PlayLooping();
            gameTimer.Start(); 
            this.Invalidate(); 
        }
    }
}
