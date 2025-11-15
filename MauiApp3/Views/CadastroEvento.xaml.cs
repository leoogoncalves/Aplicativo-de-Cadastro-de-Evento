using MauiApp2.Models;

namespace MauiApp3.Views;

public partial class CadastroEvento : ContentPage
{
    public CadastroEvento()
    {
        InitializeComponent();

        BindingContext = new Evento();

        dtpck_inicio.MinimumDate = DateTime.Now;
        dtpck_inicio.MaximumDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, DateTime.Now.Day);

        dtpck_termino.MinimumDate = dtpck_inicio.Date.AddDays(1);
        dtpck_termino.MaximumDate = dtpck_termino.Date.AddMonths(6);
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            var evento = BindingContext as Evento;

            evento.DataInicio = dtpck_inicio.Date;
            evento.DataTermino = dtpck_termino.Date;

            Navigation.PushAsync(new ResumoEvento(evento));
        }
        catch (Exception ex)
        {
            DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private void dtpck_inicio_DateSelected(object sender, DateChangedEventArgs e)
    {
        DatePicker elemento = sender as DatePicker;

        DateTime data_selecionada_checkin = elemento.Date;

        dtpck_termino.MinimumDate = data_selecionada_checkin.AddDays(1);
        dtpck_termino.MaximumDate = data_selecionada_checkin.AddMonths(6);
    }
}