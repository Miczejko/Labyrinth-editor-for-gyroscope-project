using System;
using System.IO.Ports;

namespace Labyrinth_Editor
{
    public partial class Form1 : Form
    {
        const int HEIGHT = 64;
        const int WIDTH = 128;

        const int CELL_SIZE = 4;
        byte[,] maze = new byte[WIDTH, HEIGHT];

        bool drawing = false;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            for (int y = 0; y < HEIGHT; y++)
            {
                for (int x = 0; x < WIDTH; x++)
                {
                    if (maze[x, y] == 1)
                    {
                        g.FillRectangle(
                            Brushes.Black,
                            x * CELL_SIZE,
                            y * CELL_SIZE,
                            CELL_SIZE,
                            CELL_SIZE
                        );
                    }
                }
            }
        }


        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            drawing = true;
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            drawing = false;
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!drawing) return;

            int x = e.X / CELL_SIZE;
            int y = e.Y / CELL_SIZE;

            if (x >= 0 && x < WIDTH && y >= 0 && y < HEIGHT)
            {
                if (e.Button == MouseButtons.Right)
                {
                    maze[x, y] = 0;
                    panel1.Invalidate();
                }
                else
                {
                    maze[x, y] = 1;
                    panel1.Invalidate();
                }
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            SerialPort uart = new SerialPort(
                Port_COM.Text,
                Convert.ToInt32(Baud_rate.Text),
                Parity.None,
                8,
                StopBits.One
            );
            uart.Open();
            uart.DataReceived += Uart_DataReceived;

            byte[] buffer = new byte[WIDTH * HEIGHT + 2];
            buffer[0] = 0xAA;
            for(int i=0; i < HEIGHT; i++)
            {
                for(int j=0; j< WIDTH; j++)
                {
                    buffer[1+128*i+j] = maze[j,i];
                }
            }
            buffer[buffer.Length - 1] = 0x55;

            uart.Write(buffer, 0, buffer.Length);
            await Task.Delay(1000);
            uart.Close();
        }

        private void Uart_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort sp = (SerialPort)sender;
            int b = sp.ReadByte(); // Odczyt **jednego bajtu**
            char received = (char)b;

            // Wyświetlenie w TextBox (Invoke potrzebny w WinForms)
            this.Invoke((MethodInvoker)delegate
            {
                label1.Text = (received.ToString());
            });
        }
    }
}
