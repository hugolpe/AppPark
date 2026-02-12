using CommunityToolkit.Maui.Views;

namespace AppPark.Popups;

public partial class BlockedCallPopup : Popup
{
    public BlockedCallPopup(string numero)
    {
        InitializeComponent();
        lblNumero.Text = numero;
    }

    private void OnCloseClicked(object sender, EventArgs e)
    {
        Close();
    }
}
