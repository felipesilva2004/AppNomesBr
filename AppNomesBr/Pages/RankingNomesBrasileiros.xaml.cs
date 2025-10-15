namespace AppNomesBr;

public partial class NovaConsultaNome : ContentPage
{
    public NovaConsultaNome()
    {
        InitializeComponent();
    }

    private void Consultar_Clicked(object sender, EventArgs e)
    {
        string nome = NomeEntry.Text;
        string sexo = SexoPicker.SelectedItem?.ToString() ?? "Não informado";

        ResultadoLabel.Text = $"O nome {nome} ({sexo}) está entre os mais populares!";
    }
}
