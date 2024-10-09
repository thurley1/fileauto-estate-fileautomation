<%@ Control Language="C#" CodeBehind="PagerBar.ascx.cs" Inherits="Harborline.Portal.Controls.PagerBar" %>

<asp:Panel ID="Host" runat="server" CssClass="pagerbar">
  <asp:Literal ID="Caption" runat="server" />
  <asp:Repeater ID="Rows" runat="server" />
</asp:Panel>
