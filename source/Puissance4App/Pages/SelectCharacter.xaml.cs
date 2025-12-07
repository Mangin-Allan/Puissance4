namespace Puissance4App.Pages;

public partial class SelectCharacter : ContentPage
{
    public event EventHandler<string> CharacterSelected;

    /// <summary>
    /// Créer la page de choix de l'image.
    /// </summary>
    public SelectCharacter()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Dans le cas où une image est séléctionné
    /// Rend le changement effectif à la page qui le demande, et retoure à la page précédante.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void ChooseCharacterClicked(object sender, EventArgs e)
    {
        ImageButton button = (ImageButton)sender;
        string characterImage = (string)button.CommandParameter;

        CharacterSelected?.Invoke(this, characterImage);

        await Navigation.PopAsync();
    }

}