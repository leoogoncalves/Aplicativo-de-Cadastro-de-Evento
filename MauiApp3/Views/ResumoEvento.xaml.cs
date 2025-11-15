using MauiApp2.Models;

namespace MauiApp3.Views;

public partial class ResumoEvento : ContentPage
{
    public ResumoEvento(Evento evento)
    {
        InitializeComponent();
        BindingContext = evento;
    }
}