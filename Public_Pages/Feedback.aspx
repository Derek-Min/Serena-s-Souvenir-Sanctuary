<%@ Page Title="" Language="C#" MasterPageFile="~/MaterPages/Site.master"
    AutoEventWireup="true" CodeFile="Feedback.aspx.cs" Inherits="Public_Pages_Feedback" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <div class="container py-4">
    <h2 class="section-title">Send Us Your Feedback</h2>

    <asp:ValidationSummary ID="ValidationSummary1" runat="server"
        CssClass="text-danger" ValidationGroup="fb" />

    <div class="row">
      <div class="col-lg-6">
        <div class="mb-3">
          <label for="txtTitle" class="form-label">Title</label>
          <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control form-field" />
          <asp:RequiredFieldValidator ID="rfvTitle" runat="server"
              ControlToValidate="txtTitle" ErrorMessage="Title is required."
              CssClass="text-danger" Display="Dynamic" ValidationGroup="fb" />
        </div>

        <div class="mb-3">
          <label for="txtRemark" class="form-label">Your Message</label>
          <asp:TextBox ID="txtRemark" runat="server" TextMode="MultiLine" Rows="5"
              CssClass="form-control form-field" />
          <asp:RequiredFieldValidator ID="rfvRemark" runat="server"
              ControlToValidate="txtRemark" ErrorMessage="Message is required."
              CssClass="text-danger" Display="Dynamic" ValidationGroup="fb" />
        </div>

        <asp:Button ID="btnSendFeedback" runat="server" CssClass="btn btn-primary"
            Text="Send" OnClick="btnSendFeedback_Click" ValidationGroup="fb" />
        <asp:Label ID="lblFeedbackStatus" runat="server" CssClass="ms-3"></asp:Label>
      </div>
    </div>
  </div>
</asp:Content>
