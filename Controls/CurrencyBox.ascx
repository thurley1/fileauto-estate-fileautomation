<%@ Control Language="C#" CodeBehind="CurrencyBox.ascx.cs" Inherits="Harborline.Portal.Controls.CurrencyBox" %>

<asp:Panel ID="Host" runat="server" CssClass="currencybox">
  <asp:Literal ID="Caption" runat="server" />
  <asp:Repeater ID="Rows" runat="server" />
</asp:Panel>
