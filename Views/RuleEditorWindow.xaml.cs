using System.Globalization;
using System.Windows;
namespace FreeAppLock.Views;
public partial class RuleEditorWindow : Window
{
    public LockRule Result { get; private set; }=new();
    public RuleEditorWindow(string name,LockRule rule)
    {
        InitializeComponent();Title=App.DisplayName+" — Protection rule";
        Heading.Text="Application rule";
        Scope.Text=name+" — applies to each application window.";
        AwayEnabled.IsChecked=rule.AwaySeconds!=null;AwayMinutes.Text=((rule.AwaySeconds??0)/60.0).ToString("0.###",CultureInfo.InvariantCulture);
        MaximumEnabled.IsChecked=rule.MaximumUnlockedSeconds!=null;MaximumMinutes.Text=((rule.MaximumUnlockedSeconds??1800)/60.0).ToString("0.###",CultureInfo.InvariantCulture);
        MinimizeLocks.IsChecked=rule.LockOnMinimize;
    }
    static bool Minutes(string text,bool allowZero,out int seconds)
    {
        seconds=0;if(!decimal.TryParse(text.Trim().Replace(',', '.'),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out var minutes) || minutes<0 || minutes>1440)return false;
        seconds=(int)Math.Round(minutes*60,MidpointRounding.AwayFromZero);return allowZero || seconds>0;
    }
    void Cancel_Click(object sender,RoutedEventArgs e)=>DialogResult=false;
    void Save_Click(object sender,RoutedEventArgs e)
    {
        int away=0,maximum=0;
        if(AwayEnabled.IsChecked==true&&!Minutes(AwayMinutes.Text,true,out away)){Feedback.Text="Away delay: enter 0–1440 minutes.";return;}
        if(MaximumEnabled.IsChecked==true&&!Minutes(MaximumMinutes.Text,false,out maximum)){Feedback.Text="Session limit: enter a positive duration up to 1440 minutes.";return;}
        Result=new LockRule { AwaySeconds=AwayEnabled.IsChecked==true?away:null,MaximumUnlockedSeconds=MaximumEnabled.IsChecked==true?maximum:null,LockOnMinimize=MinimizeLocks.IsChecked==true };
        DialogResult=true;
    }
}
