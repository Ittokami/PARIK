using Microsoft.Maui.Controls;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PARIK.Views;

public partial class ContaPage : ContentView
{
    public ContaPage()
    {
        InitializeComponent();
        Shell.SetNavBarIsVisible(this, false);
        LoadContaPage(); // mostra a Home por padrão
    }

    private async Task AnimateClick(View view)
    {
        if (view == null) return;

        try
        {
            await view.ScaleTo(0.92, 80, Easing.Linear);
            await view.ScaleTo(1.0, 80, Easing.Linear);
        }
        catch { /* swallow animation exceptions */ }
    }

    private void LoadContaPage()
    {
        ContentBottom.Content = new ContaPerfilPage();
    }

    private void LoadAdminPage()
    {
        ContentBottom.Content = new AdminPage();
    }

    private void LoadEditarPage()
    {
        ContentBottom.Content = new EditarPerfilPage();
    }

    // Helper: encontra o elemento visual que contém o recognizer
    private VisualElement FindElementWithRecognizer(Element root, TapGestureRecognizer recognizer)
    {
        if (root == null)
            return null;

        // Verifica se é um View (que tem GestureRecognizers)
        if (root is View view)
        {
            var grs = view.GestureRecognizers;
            if (grs != null && grs.Contains(recognizer))
                return view;
        }

        // Percorre os filhos do elemento atual
        if (root is IElementController controller)
        {
            foreach (var child in controller.LogicalChildren)
            {
                var found = FindElementWithRecognizer(child, recognizer);
                if (found != null)
                    return found;
            }
        }

        return null;
    }

    // Event handlers usados no XAML (sender será o TapGestureRecognizer)
    private async void OnEditarClicked(object sender, EventArgs e)
    {
        ResetIcons();
        IconEditar.Source = "useredit_filled.png";
        var recognizer = sender as TapGestureRecognizer;
        var view = FindElementWithRecognizer(this, recognizer) as View;
        await AnimateClick(view);
        LoadEditarPage();
    }

    private async void OnAdminClicked(object sender, EventArgs e)
    {
        ResetIcons();
        IconAdmin.Source = "profile_y.png";
        var recognizer = sender as TapGestureRecognizer;
        var view = FindElementWithRecognizer(this, recognizer) as View;
        await AnimateClick(view);
        LoadAdminPage();
    }

    private async void OnContaClicked(object sender, EventArgs e)
    {
        ResetIcons();
        IconConta.Source = "user_w.png";
        var recognizer = sender as TapGestureRecognizer;
        var view = FindElementWithRecognizer(this, recognizer) as View;
        await AnimateClick(view);
        LoadContaPage();
    }
    private void ResetIcons()
    {
        IconConta.Source = "user_icon_w";
        IconAdmin.Source = "profile_w.png";
        IconEditar.Source = "useredit_w.png";
    }
}
