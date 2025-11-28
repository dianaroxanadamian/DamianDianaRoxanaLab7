using DamianDianaRoxanaLab7.Models;

namespace DamianDianaRoxanaLab7;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();
    }

    async void OnSaveClicked(object sender, EventArgs e)
    {
        var sl = (ShopList)BindingContext;
        sl.Date = DateTime.Now;

        await App.Database.SaveShopListAsync(sl);
        await Navigation.PopAsync();
    }

    async void OnDeleteClicked(object sender, EventArgs e)
    {
        var sl = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(sl);
        await Navigation.PopAsync();
    }
}
