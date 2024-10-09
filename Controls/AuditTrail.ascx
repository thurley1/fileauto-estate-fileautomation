<%@ Control Language="C#" CodeBehind="AuditTrail.ascx.cs" Inherits="Harborline.Portal.Controls.AuditTrail" %>

<asp:Panel ID="Host" runat="server" CssClass="audittrail">
  <asp:Literal ID="Caption" runat="server" />
  <asp:Repeater ID="Rows" runat="server" />
</asp:Panel>
