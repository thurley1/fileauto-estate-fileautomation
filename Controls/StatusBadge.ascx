<%@ Control Language="C#" CodeBehind="StatusBadge.ascx.cs" Inherits="Harborline.Portal.Controls.StatusBadge" %>

<asp:Panel ID="Host" runat="server" CssClass="statusbadge">
  <asp:Literal ID="Caption" runat="server" />
  <asp:Repeater ID="Rows" runat="server" />
</asp:Panel>
