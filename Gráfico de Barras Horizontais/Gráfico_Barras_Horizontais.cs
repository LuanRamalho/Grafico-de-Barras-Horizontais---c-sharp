using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

public class BarraHorizontalForm : Form
{
    public BarraHorizontalForm()
    {
        this.Text = "Gráfico de Barras Horizontais";
        this.Size = new Size(700, 500);
        this.Paint += new PaintEventHandler(DesenharBarras);
        this.DoubleBuffered = true; // Evita cintilação no desenho
    }

    private void DesenharBarras(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        // Dados fornecidos
        var dados = new[] { 
            new { Nome = "A", Valor = 32f, Cor = Color.DeepSkyBlue },
            new { Nome = "B", Valor = 73f, Cor = Color.MediumPurple },
            new { Nome = "C", Valor = 11f, Cor = Color.Tomato },
            new { Nome = "D", Valor = 38f, Cor = Color.LimeGreen },
            new { Nome = "E", Valor = 16f, Cor = Color.Gold },
            new { Nome = "F", Valor = 26f, Cor = Color.DeepPink }
        };

        float valorMaximo = dados.Max(d => d.Valor);
        float total = dados.Sum(d => d.Valor);
        
        int margemEsquerda = 80;
        int margemTopo = 50;
        int larguraMaximaGrafico = 500;
        int alturaBarra = 35;
        int espacamento = 15;

        for (int i = 0; i < dados.Length; i++)
        {
            var item = dados[i];
            
            // Cálculos
            float larguraBarra = (item.Valor / valorMaximo) * larguraMaximaGrafico;
            float porcentagem = (item.Valor / total) * 100;
            int yPos = margemTopo + (i * (alturaBarra + espacamento));

            // 1. Desenha a barra
            using (SolidBrush brush = new SolidBrush(item.Cor))
            {
                g.FillRectangle(brush, margemEsquerda, yPos, larguraBarra, alturaBarra);
                g.DrawRectangle(Pens.Black, margemEsquerda, yPos, larguraBarra, alturaBarra);
            }

            // 2. Desenha o rótulo lateral (Nome)
            g.DrawString(item.Nome, new Font("Segoe UI", 10, FontStyle.Bold), 
                         Brushes.Black, margemEsquerda - 30, yPos + 8);

            // 3. Desenha o Valor e Porcentagem ao lado da barra
            string info = $"{item.Valor} ({porcentagem:F1}%)";
            g.DrawString(info, new Font("Segoe UI", 9), 
                         Brushes.DimGray, margemEsquerda + larguraBarra + 5, yPos + 8);
        }

        // Desenha a linha do eixo Y (Base)
        g.DrawLine(new Pen(Color.Black, 2), margemEsquerda, margemTopo - 10, 
                   margemEsquerda, margemTopo + (dados.Length * (alturaBarra + espacamento)));
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new BarraHorizontalForm());
    }
}