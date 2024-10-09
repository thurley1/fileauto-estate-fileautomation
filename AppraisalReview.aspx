<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AppraisalReview.aspx.cs"
         Inherits="Harborline.Portal.AppraisalReview" MasterPageFile="~/Admin.master" %>
<%@ Register TagPrefix="fa" TagName="LoanHeader" Src="~/Controls/LoanHeader.ascx" %>

<asp:Content ID="Main" ContentPlaceHolderID="Body" runat="server">

  <h2>Appraisal Review</h2>

  <fa:LoanHeader ID="Header" runat="server" />

  <asp:TextBox ID="LoanNumber" runat="server" MaxLength="20" />
  <asp:DropDownList ID="StatusFilter" runat="server" DataTextField="Name" DataValueField="Code" />
  <asp:Button ID="Search" runat="server" Text="Search" OnClick="Search_Click" />
  <asp:RequiredFieldValidator ID="LoanRequired" runat="server" ControlToValidate="LoanNumber"
      ErrorMessage="A loan number is required" />
  
  <asp:GridView ID="AppraisalReviewGrid" runat="server" AutoGenerateColumns="True" />

  <asp:Label ID="Status" runat="server" />

</asp:Content>
