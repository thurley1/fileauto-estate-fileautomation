<%@ Control Language="C#" CodeBehind="DocumentList.ascx.cs" Inherits="Harborline.Portal.Controls.DocumentList" %>

<asp:Panel ID="Host" runat="server" CssClass="documentlist">
  <asp:Literal ID="Caption" runat="server" />
  <asp:Repeater ID="Rows" runat="server" />
</asp:Panel>
