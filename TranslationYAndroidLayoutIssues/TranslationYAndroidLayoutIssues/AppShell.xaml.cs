namespace TranslationYAndroidLayoutIssues;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(ModalBottomSheetPage), typeof(ModalBottomSheetPage));
    }
}