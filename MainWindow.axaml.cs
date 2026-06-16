using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;

namespace Matriculas_Bran;

public partial class MainWindow : Window
{
    private int pasoActual = 1;

    private Random rnd = new Random();

    public MainWindow()
    {
        InitializeComponent();

        btnAnterior.Click += Anterior;
        btnSiguiente.Click += Siguiente;

        cbParentesco.SelectionChanged += MostrarOtro;

        ActualizarWizard();
    }

    private void MostrarOtro(object? sender,
        SelectionChangedEventArgs e)
    {
        if (cbParentesco.SelectedItem == null)
            return;

        string texto =
            cbParentesco.SelectedItem.ToString();

        txtOtroParentesco.IsVisible =
            texto.Contains("Otro");
    }

    private bool ValidarPaso()
    {
        if (pasoActual == 1)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
                return false;

            if (string.IsNullOrWhiteSpace(txtApellido.Text))
                return false;

            if (cbGenero.SelectedItem == null)
                return false;

            if (cbGrado.SelectedItem == null)
                return false;
        }

        if (pasoActual == 2)
        {
            if (string.IsNullOrWhiteSpace(txtAcudiente.Text))
                return false;

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
                return false;
        }

        return true;
    }

    private async void Siguiente(object? sender,
        RoutedEventArgs e)
    {
        if (!ValidarPaso())
        {
            await Mensaje(
                "Complete los datos obligatorios.");
            return;
        }

        if (pasoActual < 4)
        {
            pasoActual++;

            ActualizarWizard();
        }
        else
        {
            int codigo =
                rnd.Next(100, 999);

            await Mensaje(
                $"Matrícula registrada con código de inscripción #{codigo}-2026");
        }
    }

    private void Anterior(object? sender,
        RoutedEventArgs e)
    {
        if (pasoActual > 1)
        {
            pasoActual--;

            ActualizarWizard();
        }
    }

    private void ActualizarWizard()
    {
        panelPaso1.IsVisible = pasoActual == 1;
        panelPaso2.IsVisible = pasoActual == 2;
        panelPaso3.IsVisible = pasoActual == 3;
        panelPaso4.IsVisible = pasoActual == 4;

        btnAnterior.IsVisible = pasoActual > 1;

        btnSiguiente.Content =
            pasoActual == 4
            ? "Confirmar Matrícula"
            : "Siguiente";

        circulo1.Background =
            pasoActual >= 1
            ? Brushes.Violet
            : Brushes.LightGray;

        circulo2.Background =
            pasoActual >= 2
            ? Brushes.Violet
            : Brushes.LightGray;

        circulo3.Background =
            pasoActual >= 3
            ? Brushes.Violet
            : Brushes.LightGray;

        circulo4.Background =
            pasoActual >= 4
            ? Brushes.Violet
            : Brushes.LightGray;

        if (pasoActual == 4)
        {
            txtResumen.Text =
                "Alumno: " +
                txtNombre.Text + " " +
                txtApellido.Text +

                "\nDocumento: " +
                txtDocumento.Text +

                "\nAcudiente: " +
                txtAcudiente.Text +

                "\nTeléfono: " +
                txtTelefono.Text;
        }
    }

    private async System.Threading.Tasks.Task
        Mensaje(string texto)
    {
        Window w = new Window();

        w.Width = 350;
        w.Height = 180;
        w.Title = "Aviso";

        w.Content =
            new TextBlock
            {
                Text = texto,
                Margin = new Avalonia.Thickness(20)
            };

        await w.ShowDialog(this);
    }
}