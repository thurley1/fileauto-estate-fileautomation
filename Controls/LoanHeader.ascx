<%@ Control Language="C#" CodeBehind="LoanHeader.ascx.cs" Inherits="Harborline.Portal.Controls.LoanHeader" %>

<asp:Panel ID="Host" runat="server" CssClass="loanheader">
  <asp:Literal ID="Caption" runat="server" />
  <asp:Repeater ID="Rows" runat="server" />
</asp:Panel>
