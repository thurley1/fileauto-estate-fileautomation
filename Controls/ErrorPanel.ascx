<%@ Control Language="C#" CodeBehind="ErrorPanel.ascx.cs" Inherits="Harborline.Portal.Controls.ErrorPanel" %>

<asp:Panel ID="Host" runat="server" CssClass="errorpanel">
  <asp:Literal ID="Caption" runat="server" />
  <asp:Repeater ID="Rows" runat="server" />
</asp:Panel>
