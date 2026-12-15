using System.IO;
using System.Windows;
using System.Windows.Controls;
using FreeAppLock.Views;
namespace FreeAppLock;
public sealed class SavedRuleEntry
{
    public string Key {get;init;}="";
    public string Name {get;init;}="";
    public string Scope {get;init;}="";
    public string State {get;init;}="";
    public string Summary {get;init;}="";
    public string Id {get;init;}="";
}
public partial class MainWindow
{
    List<AppEntry> lastApplicationRows=[];
    void RefreshRuleViews()
    {
        if(ProtectedApps==null)return;
        var selected=(ProtectedApps.SelectedItem as SavedRuleEntry)?.Key;
        var entries=Config.LockedNames.OrderBy(n=>n,StringComparer.OrdinalIgnoreCase).Select(name=>new SavedRuleEntry
        {
            Key="app:"+name,Name=name,Id=name,Scope="Application",State=lastApplicationRows.FirstOrDefault(r=>r.Name.Equals(name,StringComparison.OrdinalIgnoreCase))?.State??"Not running — protection enabled",Summary=Config.RuleFor(name).Summary
        }).ToList();
        ProtectedApps.ItemsSource=entries;ProtectedApps.SelectedItem=entries.FirstOrDefault(e=>e.Key==selected);
        SavedCount.Text=$"{Config.LockedNames.Count} saved protection rule(s)";
    }
    void PageTabs_SelectionChanged(object sender,SelectionChangedEventArgs e)
    {
        if(PageTabs==null||!ReferenceEquals(e.Source,PageTabs)||LockButton==null||UnlockButton==null)return;
        bool running=PageTabs.SelectedIndex==0;LockButton.Visibility=UnlockButton.Visibility=ShowSystem.Visibility=Count.Visibility=running?Visibility.Visible:Visibility.Collapsed;
        if(SectionHeading!=null)SectionHeading.Text=PageTabs.SelectedIndex==0?"Running applications":"All saved protections";
        if(IsLoaded)RefreshRuleViews();
    }
    void AddSavedApp_Click(object sender,RoutedEventArgs e)
    {
        var picker=new Microsoft.Win32.OpenFileDialog {Title="Choose an application to protect",Filter="Windows applications (*.exe)|*.exe",CheckFileExists=true};
        if(picker.ShowDialog(this)!=true)return;
        string name=Path.GetFileNameWithoutExtension(picker.FileName);
        if(Excluded.Contains(name)){System.Windows.MessageBox.Show("This Windows/system process cannot be protected.");return;}
        EditAppRule(name);
    }
    void EditAppRule(string name)
    {
        var dialog=new RuleEditorWindow(name,Config.RuleFor(name)){Owner=this};
        if(dialog.ShowDialog()!=true||!VerifyAdmin("save protection settings for "+name))return;
        if(TryUpdateConfig(c=>{c.LockedNames.Add(name);c.AppRules[name]=dialog.Result;})){Scan();RefreshApps();RefreshRuleViews();}
    }
    void EditSavedRule_Click(object sender,RoutedEventArgs e)
    {
        if(ProtectedApps.SelectedItem is not SavedRuleEntry entry)return;
        EditAppRule(entry.Id);
    }
    void RemoveSavedRule_Click(object sender,RoutedEventArgs e)
    {
        if(ProtectedApps.SelectedItem is not SavedRuleEntry entry||!VerifyAdmin("remove protection for "+entry.Name))return;
        if(!TryUpdateConfig(c=>{c.LockedNames.Remove(entry.Id);c.AppRules.Remove(entry.Id);}))return;
        ReleaseAppWindows(entry.Id);
        RefreshApps();RefreshRuleViews();
    }
    void LockSavedNow_Click(object sender,RoutedEventArgs e)
    {
        if(ProtectedApps.SelectedItem is not SavedRuleEntry entry)return;
        foreach(var window in knownNames.Where(p=>p.Value.Equals(entry.Id,StringComparison.OrdinalIgnoreCase)).Select(p=>p.Key).ToArray())
        {approved.Remove(window);leases.Remove(window);pendingRestores.Remove(window);grace.Remove(window);awayAt.Remove(window);Minimize(window);}
        RefreshApps();RefreshRuleViews();
    }
    void ReleaseAppWindows(string name)
    {
        foreach(var hwnd in knownNames.Where(p=>p.Value.Equals(name,StringComparison.OrdinalIgnoreCase)).Select(p=>p.Key).ToArray())
        {RestoreIfMinimizedByUs(hwnd);CleanupWindow(hwnd);}
    }
}
