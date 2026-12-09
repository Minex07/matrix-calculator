using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;

namespace proiect_c_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //initializarea
        private void Form1_Load_1(object sender, EventArgs e)
        {
            SetupGrid(dataGridView1, 3, 3, true);
            SetupGrid(dataGridView2, 3, 3, true);

            SetupGrid(dataGridView3, 3, 3, false);

            dataGridView3.DefaultCellStyle.BackColor = Color.LightGray;

            dataGridView1.ReadOnly = false;
            dataGridView2.ReadOnly = false;

        }

        //butoane
        private void button1_Click_1(object sender, EventArgs e)
        {
            Calculeaza((m1, m2) => m1 + m2, "+");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Calculeaza((m1, m2) => m1 - m2, "-");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Calculeaza((m1, m2) => m1 * m2, "*");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                Matrix m1 = GetMatrixFromGrid(dataGridView1);
                bool toateZero = true;

                for (int i = 0; i < m1.Rows; i++)
                {
                    for (int j = 0; j < m1.Cols; j++)
                    {
                        if (m1[i, j] != 0)
                        {
                            toateZero = false;
                            break;
                        }
                    }
                    if (!toateZero) break;
                }

                if (toateZero)
                {
                    throw new Exception("Matricea este nula");
                }

                Matrix rezultat = m1.Transpusa();
                DisplayMatrix(dataGridView3, rezultat);

                SalveazaFisier("Transpusa", m1, null, rezultat);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare: {ex.Message}", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
        }

        //logica
        private void Calculeaza(Func<Matrix, Matrix, Matrix> operatie, string simbol)
        {
            try
            {
                //validare
                if (dataGridView1.Rows.Count == 0) throw new Exception("Prima matrice este goala");
                if (dataGridView2.Rows.Count == 0) throw new Exception("A doua matrice este goala");

                //citire
                Matrix m1 = GetMatrixFromGrid(dataGridView1);
                Matrix m2 = GetMatrixFromGrid(dataGridView2);

                //calcul
                Matrix rezultat = operatie(m1, m2);

                //afisare
                DisplayMatrix(dataGridView3, rezultat);

                double sumaElemente = rezultat.CalculateSumElements();
                string info = rezultat.GetDimensionsInfo();
                this.Text = $"Calculator Matrice {info} - (Suma elem: {sumaElemente})";
                SalveazaFisier(simbol, m1, m2, rezultat);
            }
            catch (MatrixException ex)
            {
                MessageBox.Show(ex.Message, "Eroare Matematica", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SalveazaFisier(string simbol, Matrix m1, Matrix m2, Matrix rez)
        {
            try
            {
                string caleFisier = "operatii.txt";

                using(StreamWriter sw = new StreamWriter(caleFisier, true))
                {
                    sw.WriteLine("Matricea A: ");
                    ScrieMat(sw, m1);

                    sw.WriteLine();
                    sw.WriteLine($"   {simbol}   ");
                    sw.WriteLine();

                    if (m2 != null)
                    {
                        sw.WriteLine("Matricea B: ");
                        ScrieMat(sw, m2);
                        sw.WriteLine();
                        sw.WriteLine("   =   ");
                        sw.WriteLine();
                    }
                    else
                    {
                        sw.WriteLine("   =   ");
                        sw.WriteLine();
                    }

                    sw.WriteLine("Rezultat: ");
                    ScrieMat(sw, rez);

                    sw.WriteLine();
                    sw.WriteLine("------------------");
                    sw.WriteLine();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Eroare: {ex.Message}");
            }

        }

        private void ScrieMat(StreamWriter sw, Matrix m)
        {
            for (int i = 0; i < m.Rows; i++) 
            {
                for (int j = 0; j < m.Cols; j++)
                {
                    sw.Write($"{m[i, j].ToString().PadRight(3)}");
                }
                sw.WriteLine();
            }
        }


        private void SetupGrid(DataGridView grid, int rows, int cols, bool editable)
        {
            grid.Columns.Clear();
            grid.Rows.Clear();

            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.RowHeadersVisible = false;
            grid.ColumnHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;


            grid.ReadOnly = !editable;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;

            if (editable)
            {
                grid.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
            }

            int dimensiuneCelula = 100;
            for (int j = 0; j < cols; j++)
            {
                grid.Columns.Add($"Col{j}", "");
                grid.Columns[j].Width = dimensiuneCelula;
            }
            if (rows > 0)
            {
                grid.Rows.Add(rows);
            }

            foreach (DataGridViewRow row in grid.Rows)
            {
                row.Height = dimensiuneCelula;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    grid.Rows[i].Cells[j].Value = 0;
                }
            }

            grid.DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        private Matrix GetMatrixFromGrid(DataGridView grid)
        {
            if (grid.Rows.Count == 0 || grid.Columns.Count == 0)
            {
                throw new Exception("Matrice goala");
            }

            int rows = grid.Rows.Count;
            int cols = grid.Columns.Count;

            Matrix m = new Matrix(rows, cols);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    var celula = grid.Rows[i].Cells[j].Value;

                    if (celula == null || string.IsNullOrWhiteSpace(celula.ToString()))
                    {
                        m[i, j] = 0;
                        continue;
                    }

                    string text = celula.ToString().Trim();

                    if (text.Length > 1 && text.StartsWith("0") && !text.StartsWith("0,"))
                    {
                        throw new Exception($"Eroare la linia {i + 1}, coloana {j + 1}:Formatul '{text}' este gresit(nu pune 0 in fata)");
                    }

                    if (double.TryParse(text, out double val))
                    {
                        m[i, j] = val;
                    }
                    else
                    {
                        throw new Exception($"Eroare la linia {i + 1}, coloana {j + 1}:Valoarea '{text}' nu este un numar valid");
                    }
                }
            }
            return m;
        }

        private void DisplayMatrix(DataGridView grid, Matrix m)
        {
            SetupGrid(grid, m.Rows, m.Cols, false);

            for (int i = 0; i < m.Rows; i++)
            {
                for (int j = 0; j < m.Cols; j++)
                {
                    grid.Rows[i].Cells[j].Value = m[i, j];
                }
            }
        }
    }


    public interface IMatrixOperations
    {
        Matrix Transpusa();
        double CalculateSumElements();
    }

    public class MatrixException : Exception
    {
        public MatrixException(string message) : base(message) { }
    }

    public abstract class BaseMatrix
    {
        public int Rows { get; protected set; }
        public int Cols { get; protected set; }
        public abstract string GetDimensionsInfo();
    }

    public class Matrix : BaseMatrix, IMatrixOperations
    {
        private double[,] data;

        public Matrix(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            data = new double[rows, cols];
        }

        public double this[int i, int j]
        {
            get => data[i, j];
            set => data[i, j] = value;
        }

        public static Matrix operator +(Matrix m1, Matrix m2)
        {
            if (m1.Rows != m2.Rows || m1.Cols != m2.Cols)
                throw new MatrixException("Dimensiuni diferite");

            Matrix res = new Matrix(m1.Rows, m1.Cols);
            for (int i = 0; i < m1.Rows; i++)
                for (int j = 0; j < m1.Cols; j++)
                    res[i, j] = m1[i, j] + m2[i, j];
            return res;
        }

        public static Matrix operator -(Matrix m1, Matrix m2)
        {
            if (m1.Rows != m2.Rows || m1.Cols != m2.Cols)
                throw new MatrixException("Dimensiuni diferite");

            Matrix res = new Matrix(m1.Rows, m1.Cols);
            for (int i = 0; i < m1.Rows; i++)
                for (int j = 0; j < m1.Cols; j++)
                    res[i, j] = m1[i, j] - m2[i, j];
            return res;
        }

        public static Matrix operator *(Matrix m1, Matrix m2)
        {
            if (m1.Cols != m2.Rows)
                throw new MatrixException("Nr. coloane M1 diferit de Nr. linii M2");

            Matrix res = new Matrix(m1.Rows, m2.Cols);
            for (int i = 0; i < m1.Rows; i++)
                for (int j = 0; j < m2.Cols; j++)
                    for (int k = 0; k < m1.Cols; k++)
                        res[i, j] += m1[i, k] * m2[k, j];
            return res;
        }

        public Matrix Transpusa()
        {
            Matrix res = new Matrix(Cols, Rows);
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                    res[j, i] = data[i, j];
            return res;
        }

        public double CalculateSumElements()
        {
            List<double> elements = new List<double>();
            foreach (var val in data) elements.Add(val);
            return elements.Sum(x => x);
        }

        public override string GetDimensionsInfo()
        {
            return $"{Rows} x {Cols}";
        }
    }
}