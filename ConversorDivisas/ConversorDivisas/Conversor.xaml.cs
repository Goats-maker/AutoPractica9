namespace ConversorDivisas;

public partial class Conversor : ContentPage
{
    // Tasas de cambio fijas (USD a otra moneda)
    private const double TASA_EURO = 0.92;
    private const double TASA_LIBRA = 0.79;
    private const double TASA_QUETZAL = 7.80;
    public Conversor()
	{
		InitializeComponent();
	}

    private async void btnConvertir_Clicked(object sender, EventArgs e)
    {
        // 1. Validar que se haya ingresado un monto
        if (string.IsNullOrWhiteSpace(entryMonto.Text))
        {
            await DisplayAlertAsync("Monto requerido", "Por favor, ingresa el monto en dólares.", "OK");
            return;
        }

        // 2. Validar que se haya seleccionado una moneda del Picker
        if (pickerMoneda.SelectedIndex == -1)
        {
            await DisplayAlertAsync("Divisa no seleccionada", "Por favor, selecciona la divisa a la que deseas convertir.", "OK");
            return;
        }

        // 3. Validar que el monto sea un número válido y mayor a cero
        if (double.TryParse(entryMonto.Text, out double monto) && monto > 0)
        {
            double resultado = 0;
            string simbolo = "";

            // Evaluar la opción seleccionada en el Picker
            switch (pickerMoneda.SelectedIndex)
            {
                case 0: // Dólar a Euro
                    resultado = monto * TASA_EURO;
                    simbolo = "€";
                    break;
                case 1: // Dólar a Libra Esterlina
                    resultado = monto * TASA_LIBRA;
                    simbolo = "£";
                    break;
                case 2: // Dólar a Quetzal
                    resultado = monto * TASA_QUETZAL;
                    simbolo = "Q";
                    break;
            }

            // Mostrar el resultado formateado a 2 decimales
            entryResultado.Text = $"{simbolo} {resultado:F2}";
        }
        else
        {
            await DisplayAlertAsync("Monto inválido", "Por favor, ingresa un valor numérico mayor a 0.", "OK");
        }
    }
}