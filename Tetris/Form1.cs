namespace Tetris
{
    public partial class Game : Form
    {
        private Tetromino _currentPiece;
        private int cols = 10; // Размер ячейки в пикселях
        private int rows = 20; // Количество строк по вертикали
        private int cellSize = 30; // Размер стороны квадрата в пикселях
        public int total = 0;
        private int[,] matryx = new int[,]
        {
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0}
        };
        public Game(int speed)
        {
            InitializeComponent();
            this.KeyPreview = true;
            SetupGrid();
            int[,] shape = GetRandomShape();
            Color[] palette =
            [
                Color.Green,
                Color.Red,
                Color.Orange,
                Color.Yellow,
                Color.Purple,
                Color.Turquoise,
                Color.Blue
            ];
            Color randomPaletteColor = GetRandomColor();
            _currentPiece = new Tetromino(shape, randomPaletteColor);
            _currentPiece.X = 4;
            _currentPiece.Y = 0;
            gameTimer.Interval = speed;
        }
        private void Game_Load(object sender, EventArgs e)
        {
            gameTimer.Start();
        }
        private void StartGame(int speed)
        {
            this.Hide();
            using (Game game = new Game(speed))
            {
                game.ShowDialog(this);
            }
            this.Show();
        }
        private void btnEasy_Click(object sender, EventArgs e) => StartGame(1000);
        private void btnNormal_Click(object sender, EventArgs e) => StartGame(500);
        private void btnHard_Click(object sender, EventArgs e) => StartGame(150);
        private void SetupGrid()
        {
            pictureBox1.ClientSize = new Size(cols * cellSize + 1, rows * cellSize + 1);
        }
        public Color GetRandomColor()
        {
            Color[] palette =
            [
                Color.Green,
                Color.Red,
                Color.Orange,
                Color.Yellow,
                Color.Purple,
                Color.Turquoise,
                Color.Blue
            ];
            Color randomPaletteColor = palette[Random.Shared.Next(palette.Length)];
            return randomPaletteColor;
        }
        public int[,] GetRandomShape()
        {
            List<int[,]> shapes = new List<int[,]>();
            int[,] shape1 =
            {
                {1, 1},
                {1, 1}
            };
            shapes.Add(shape1);
            int[,] shape2 =
            {
                {0, 0, 1},
                {1, 1, 1}
            };
            shapes.Add(shape2);
            int[,] shape3 =
            {
                {1, 0, 0},
                {1, 1, 1}
            };
            shapes.Add(shape3);
            int[,] shape4 =
            {
                { 0, 0, 0, 0},
                { 1, 1, 1, 1}
            };
            shapes.Add(shape4);
            int[,] shape5 =
            {
                {0, 1, 1},
                {1, 1, 0}
            };
            shapes.Add(shape5);
            int[,] shape6 =
            {
                {0, 1, 0},
                {1, 1, 1}
            };
            shapes.Add(shape6);
            int[,] shape7 =
            {
                {1, 1, 0},
                {0, 1, 1}
            };

            shapes.Add(shape7);
            var matryces = new List<int>();
            int[,] total = shapes[Random.Shared.Next(shapes.Count)];
            return total;
        }
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {

            using (Pen gridPen = new Pen(Color.Gray, 1))
            {
                // Прорисовка 11 вертикальныз линий (границы для 10 столбцов)
                for (int i = 0; i <= cols; i++)
                {
                    float x = i * cellSize;
                    e.Graphics.DrawLine(gridPen, x, 0, x, rows * cellSize);
                }
                // Прорисовка 21 горизонтальной линии (границы для 20 строк)
                for (int i = 0; i <= rows; i++)
                {
                    float y = i * cellSize;
                    e.Graphics.DrawLine(gridPen, 0, y, cols * cellSize, y);
                }
            }

            using (SolidBrush matryxBrush = new SolidBrush(Color.DarkGray))
            {
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        if (matryx[i, j] == 1)
                        {
                            int x = j * cellSize;
                            int y = i * cellSize;
                            e.Graphics.FillRectangle(matryxBrush, x, y, cellSize, cellSize);
                        }
                    }
                }
            }
            // Создаём кисть цвета моей фигуры (используй using, чтобы не забивать память)
            using (SolidBrush brush = new SolidBrush(_currentPiece.BlockColor))
            {
                // Внешний проходится по строкам (Y)
                for (int i = 0; i < _currentPiece.Shape.GetLength(0); i++)
                {
                    // Внутренний проходится по столбцам (X)
                    for (int j = 0; j < _currentPiece.Shape.GetLength(1); j++)
                    {
                        // Если в массиве фигуры тут единица - значит, здесь есть блок
                        if (_currentPiece.Shape[i, j] == 1)
                        {
                            float x = (_currentPiece.X + j) * cellSize;
                            float y = (_currentPiece.Y + i) * cellSize;
                            // Рисуем квадрат
                            e.Graphics.FillRectangle(brush, x, y, cellSize, cellSize);
                        }
                    }
                }
            }
        }
        public class Tetromino
        {
            // Визуализация фигуры
            public int[,] Shape { get; set; }
            // Какого она будет цвета
            public Color BlockColor { get; set; }
            // Где она находится на поле
            public int X { get; set; }
            public int Y { get; set; }
            // Конструктор: мы просто даём ему форму и цвет
            public Tetromino(int[,] shape, Color color)
            {
                Shape = shape;
                BlockColor = color;
                X = 3; // Появляется по центру сверху
                Y = 0;
            }
        }
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            // Если внизу нет столкновения
            if (!IsCollision(_currentPiece.X, _currentPiece.Y + 1)) _currentPiece.Y++;
            else
            {
                for (int i = 0; i < _currentPiece.Shape.GetLength(0); i++)
                {
                    for (int j = 0; j < _currentPiece.Shape.GetLength(1); j++)
                    {
                        if (_currentPiece.Shape[i, j] == 1)
                        {
                            // Координаты строки в матрице
                            int x = _currentPiece.Y + i;
                            // Координаты столбца в матрице
                            int y = _currentPiece.X + j;
                            matryx[x, y] = 1;
                        }
                    }
                }
                CheckAndClearLines();
                int[,] shape = GetRandomShape();
                Color randomPaletteColor = GetRandomColor();
                _currentPiece = new Tetromino(shape, randomPaletteColor);
                _currentPiece.X = 4;
                _currentPiece.Y = 0;
                if (IsCollision(_currentPiece.X, _currentPiece.Y))
                {
                    gameTimer.Stop();
                    MessageBox.Show($"Ваш результат {total}", "GAME OVER!");
                    this.Close();
                    return;
                }
            }
            pictureBox1.Invalidate();
        }

        public bool IsCollision(int newX, int newY)
        {
            for (int i = 0; i < _currentPiece.Shape.GetLength(0); i++)
            {
                for (int j = 0; j < _currentPiece.Shape.GetLength(1); j++)
                {
                    // Проверка только тех клеток фигуры, где есть кубик 1 
                    if (_currentPiece.Shape[i, j] == 1)
                    {
                        // Проверка на выход за левую или правую стенку 
                        if (newX + j < 0 || newX + j >= cols) return true;
                        // Проверка на выход за нижнюю границу (пол)
                        if (newY + i >= rows) return true;
                        if (matryx[newY + i, newX + j] == 1) return true;
                    }
                }
            }
            return false; // Если не врезались - путь свободен
        }
        public void CheckAndClearLines()
        {
            //  по строкам снизу вверх
            for (int i = 0; i < rows; i++)
            {
                int sum = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (matryx[i, j] == 1) sum++;
                }
                if (sum == 10)
                {
                    // Сдвигаем все строки, которые находятся выше этой, на одну клетку вниз
                    for (int k = i; k > 0; k--) // k - это текущая строка которую надо переписать 
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            matryx[k, j] = matryx[k - 1, j]; // Тут берётся строка сверху и кладется туда
                        }
                    }
                    // Самая верхняя строка очищается (заполняется нулями)
                    for (int j = 0; j < cols; j++)
                    {
                        matryx[0, j] = 0;
                    }
                    // Теперь на месте i строки находится то что было сверху.
                    // Мне нужно проверить эту же строку ещё раз! Поэтому совершаю шаг назад:
                    i--;
                    total += 100;
                    labelRes.Text = $"{total}";
                }
            }
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A)
            {
                // Проверка X - 1 (сдвиг влево)
                if (!IsCollision(_currentPiece.X - 1, _currentPiece.Y)) _currentPiece.X--;
            }
            else if (e.KeyCode == Keys.D)
            {// Проверка X - 1 (сдвиг вправо)
                if (!IsCollision(_currentPiece.X + 1, _currentPiece.Y)) _currentPiece.X++;
            }
            else if (e.KeyCode == Keys.E)
            {
                int rows = _currentPiece.Shape.GetLength(0);
                int cols = _currentPiece.Shape.GetLength(1);
                int[,] oldShape = _currentPiece.Shape;
                int[,] rotated = new int[cols, rows];
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        rotated[j, rows - 1 - i] = _currentPiece.Shape[i, j];
                    }
                }
                _currentPiece.Shape = rotated;
                if (IsCollision(_currentPiece.X, _currentPiece.Y)) _currentPiece.Shape = oldShape;
            }
            else if (e.KeyCode == Keys.Q)
            {
                int rows = _currentPiece.Shape.GetLength(0);
                int cols = _currentPiece.Shape.GetLength(1);
                int[,] oldShape = _currentPiece.Shape;
                int[,] rotated = new int[cols, rows];
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        rotated[cols - 1 - j, i] = _currentPiece.Shape[i, j];
                    }
                }
                _currentPiece.Shape = rotated;
                if (IsCollision(_currentPiece.X, _currentPiece.Y)) _currentPiece.Shape = oldShape;
            }
            if (e.KeyCode == Keys.Space)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
            }
            pictureBox1.Invalidate();
        }
        private void Game_FormClosed(object sender, FormClosedEventArgs e)
        {
            MessageBox.Show($"Ваш результат {total}", "GAME OVER!");
            this.Close();
            gameTimer.Stop();
        }
    }
}
