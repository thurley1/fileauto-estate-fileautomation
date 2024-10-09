<%@ Control Language="C#" CodeBehind="InvestorPicker.ascx.cs" Inherits="Harborline.Portal.Controls.InvestorPicker" %>

<asp:Panel ID="Host" runat="server" CssClass="investorpicker">
  <asp:Literal ID="Caption" runat="server" />
  <asp:Repeater ID="Rows" runat="server" />
</asp:Panel>
