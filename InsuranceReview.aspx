<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="InsuranceReview.aspx.cs"
         Inherits="Harborline.Portal.InsuranceReview" MasterPageFile="~/Site.master" %>
<%@ Register TagPrefix="fa" TagName="LoanHeader" Src="~/Controls/LoanHeader.ascx" %>

<asp:Content ID="Main" ContentPlaceHolderID="Body" runat="server">

  <h2>Insurance Review</h2>

  <fa:LoanHeader ID="Header" runat="server" />

  <asp:TextBox ID="LoanNumber" runat="server" MaxLength="20" />
  <asp:DropDownList ID="StatusFilter" runat="server" DataTextField="Name" DataValueField="Code" />
  <asp:Button ID="Search" runat="server" Text="Search" OnClick="Search_Click" />
  <asp:RequiredFieldValidator ID="LoanRequired" runat="server" ControlToValidate="LoanNumber"
      ErrorMessage="A loan number is required" />
  
  <asp:SqlDataSource ID="InsuranceReviewSource" runat="server"
      ConnectionString="<%$ ConnectionStrings:ServicingDb %>"
      SelectCommand="SELECT t.InsurancePolicyId, t.LoanNumber, t.Status, l.InvestorId FROM dbo.InsurancePolicy t INNER JOIN dbo.Loan l ON l.LoanId = t.LoanId WHERE t.Status &lt;&gt; 'Void'" />
  <asp:GridView ID="InsuranceReviewGrid" runat="server" DataSourceID="InsuranceReviewSource"
      AllowPaging="True" PageSize="<%$ AppSettings:GridPageSize %>" />

  <asp:Label ID="Status" runat="server" />

</asp:Content>
