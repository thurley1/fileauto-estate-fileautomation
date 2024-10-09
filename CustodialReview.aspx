<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CustodialReview.aspx.cs"
         Inherits="Harborline.Portal.CustodialReview" MasterPageFile="~/Site.master" %>
<%@ Register TagPrefix="fa" TagName="LoanHeader" Src="~/Controls/LoanHeader.ascx" %>

<asp:Content ID="Main" ContentPlaceHolderID="Body" runat="server">

  <h2>Custodial Review</h2>

  <fa:LoanHeader ID="Header" runat="server" />

  <asp:TextBox ID="LoanNumber" runat="server" MaxLength="20" />
  <asp:DropDownList ID="StatusFilter" runat="server" DataTextField="Name" DataValueField="Code" />
  <asp:Button ID="Search" runat="server" Text="Search" OnClick="Search_Click" />
  <asp:RequiredFieldValidator ID="LoanRequired" runat="server" ControlToValidate="LoanNumber"
      ErrorMessage="A loan number is required" />
  
  <asp:GridView ID="CustodialReviewGrid" runat="server" AutoGenerateColumns="True" />

  <asp:Label ID="Status" runat="server" />

</asp:Content>
