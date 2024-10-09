<%@ Control Language="C#" CodeBehind="DateRange.ascx.cs" Inherits="Harborline.Portal.Controls.DateRange" %>

<asp:Panel ID="Host" runat="server" CssClass="daterange">
  <asp:Literal ID="Caption" runat="server" />
  <asp:Repeater ID="Rows" runat="server" />
</asp:Panel>
