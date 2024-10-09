<%@ Control Language="C#" CodeBehind="FileUpload.ascx.cs" Inherits="Harborline.Portal.Controls.FileUpload" %>

<asp:Panel ID="Host" runat="server" CssClass="fileupload">
  <asp:Literal ID="Caption" runat="server" />
  <asp:Repeater ID="Rows" runat="server" />
</asp:Panel>
