namespace MauiAppHotel.Views;

public partial class Introducao : ContentPage
{
    public Introducao()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ContratacaoHospedagem());
    }
}