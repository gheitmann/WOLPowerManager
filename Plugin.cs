using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using MediaPortal.Configuration;
using MediaPortal.GUI.Library;
using MediaPortal.Profile;

namespace WOLPowerManager
{
  public class Plugin : IPlugin, ISetupForm
  {
    private const string Section = "wolpowermanager";
    internal static List<Target> LoadTargets()
    {
      var list = new List<Target>();
      using (var xml = new Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml")))
      {
        string raw = xml.GetValueAsString(Section, "targets", "");
        foreach (string entry in raw.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
        {
          string[] p = entry.Split('|');
          if (p.Length >= 1) list.Add(new Target { Mac = p[0].Trim(), Broadcast = p.Length > 1 && p[1].Trim().Length > 0 ? p[1].Trim() : "255.255.255.255" });
        }
      }
      return list;
    }
    internal static void SaveTargets(List<Target> targets)
    {
      var parts = new List<string>();
      foreach (var t in targets) parts.Add(t.Mac + "|" + t.Broadcast);
      using (var xml = new Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml")))
      {
        xml.SetValue(Section, "targets", string.Join(";", parts.ToArray()));
      }
    }
    public static void SendAll(string reason)
    {
      foreach (var t in LoadTargets())
      {
        try
        {
          SendMagicPacket(t.Mac, t.Broadcast);
          Log.Info("WOLPowerManager: sent wake packet to {0} via {1} ({2})", t.Mac, t.Broadcast, reason);
        }
        catch (Exception ex)
        {
          Log.Error("WOLPowerManager: send to {0} failed: {1}", t.Mac, ex.Message);
        }
      }
    }
    private static void SendMagicPacket(string mac, string broadcast)
    {
      byte[] addr = ParseMac(mac);
      byte[] packet = new byte[102];
      for (int i = 0; i < 6; i++) packet[i] = 0xFF;
      for (int i = 1; i <= 16; i++) Buffer.BlockCopy(addr, 0, packet, i * 6, 6);
      using (var udp = new UdpClient())
      {
        udp.EnableBroadcast = true;
        udp.Send(packet, packet.Length, broadcast, 9);
      }
    }
    public static byte[] ParseMac(string mac)
    {
      string hex = mac.Replace(":", "").Replace("-", "").Replace(" ", "").Trim();
      if (hex.Length != 12) throw new FormatException("MAC address must contain 12 hex digits");
      byte[] result = new byte[6];
      for (int i = 0; i < 6; i++) result[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
      return result;
    }
    public void Start() { SendAll("MediaPortal start"); }
    public void Stop() { SendAll("MediaPortal stop"); }
    public string PluginName() { return "WOL-PowerManager"; }
    public string Description() { return "Sends Wake-on-LAN magic packets when MediaPortal starts and stops"; }
    public string Author() { return "seppi2204; clean-room MediaPortal 1.39 rebuild by gheitmann"; }
    public void ShowPlugin() { using (var f = new ConfigForm()) f.ShowDialog(); }
    public bool CanEnable() { return true; }
    public bool DefaultEnabled() { return true; }
    public bool HasSetup() { return true; }
    public int GetWindowId() { return -1; }
    public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText = strButtonImage = strButtonImageFocus = strPictureImage = string.Empty;
      return false;
    }
  }
  public class Target { public string Mac; public string Broadcast; }
  internal class ConfigForm : Form
  {
    private ListBox list = new ListBox();
    private TextBox mac = new TextBox(), bcast = new TextBox();
    public ConfigForm()
    {
      Text = "WOL-PowerManager setup";
      Size = new Size(560, 360);
      StartPosition = FormStartPosition.CenterScreen;
      list.SetBounds(12, 12, 520, 190);
      mac.SetBounds(120, 214, 200, 24);
      bcast.SetBounds(120, 246, 200, 24);
      bcast.Text = "255.255.255.255";
      var l1 = new Label { Text = "MAC address:", Left = 12, Top = 218, Width = 100 };
      var l2 = new Label { Text = "Broadcast:", Left = 12, Top = 250, Width = 100 };
      var add = new Button { Text = "Add", Left = 340, Top = 214, Width = 80 };
      var del = new Button { Text = "Remove", Left = 340, Top = 246, Width = 80 };
      var ok = new Button { Text = "OK", Left = 345, Top = 282, Width = 80, DialogResult = DialogResult.OK };
      var cancel = new Button { Text = "Cancel", Left = 435, Top = 282, Width = 80, DialogResult = DialogResult.Cancel };
      add.Click += delegate
      {
        try
        {
          byte[] m = Plugin.ParseMac(mac.Text);
          string hex = BitConverter.ToString(m).Replace("-", ":");
          list.Items.Add(hex + "|" + bcast.Text.Trim());
          mac.Text = "";
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
      };
      del.Click += delegate { if (list.SelectedIndex >= 0) list.Items.RemoveAt(list.SelectedIndex); };
      Controls.AddRange(new Control[] { list, l1, mac, l2, bcast, add, del, ok, cancel });
      AcceptButton = ok; CancelButton = cancel;
      foreach (var t in Plugin.LoadTargets()) list.Items.Add(t.Mac + "|" + t.Broadcast);
    }
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
      if (DialogResult == DialogResult.OK)
      {
        var targets = new List<Target>();
        foreach (string item in list.Items)
        {
          string[] p = item.ToString().Split('|');
          targets.Add(new Target { Mac = p[0], Broadcast = p.Length > 1 ? p[1] : "255.255.255.255" });
        }
        Plugin.SaveTargets(targets);
      }
      base.OnFormClosing(e);
    }
  }
}
