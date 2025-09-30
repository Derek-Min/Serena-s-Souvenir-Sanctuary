<%@ Page Title="Customer Feedback" Language="C#" MasterPageFile="~/MaterPages/Site.master"
    AutoEventWireup="true" CodeFile="FeedbackList.aspx.cs" Inherits="Admin_FeedbackList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <div class="container py-4">
    <h2 class="section-title">Customer Feedback</h2>

    <div class="d-flex gap-2 align-items-center mb-3">
      <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" Width="300"
                   placeholder="Search name, email, title, remark..." />
      <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-primary" Text="Search" OnClick="btnSearch_Click" />
      <asp:Button ID="btnClear" runat="server" CssClass="btn btn-outline-secondary" Text="Clear" OnClick="btnClear_Click" />
      <asp:Label ID="lblStatus" runat="server" CssClass="ms-2 text-muted"></asp:Label>
    </div>

    <asp:GridView ID="gvFeedback" runat="server"
      CssClass="table table-striped table-bordered"
      AllowPaging="true" PageSize="10"
      AllowSorting="true"
      AutoGenerateColumns="False"
      OnPageIndexChanging="gvFeedback_PageIndexChanging"
      OnSorting="gvFeedback_Sorting">

      <Columns>
        <asp:BoundField DataField="id" HeaderText="ID" SortExpression="id" ItemStyle-Width="70" />
        <asp:BoundField DataField="created_at" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" SortExpression="created_at" />
        <asp:TemplateField HeaderText="Customer" SortExpression="customer_name">
          <ItemTemplate>
            <%# System.Web.HttpUtility.HtmlEncode(Eval("customer_name") == null ? "" : Eval("customer_name").ToString()) %><br />
            <a href='mailto:<%# System.Web.HttpUtility.HtmlAttributeEncode(Eval("email") == null ? "-" : Eval("email").ToString()) %>'>
              <%# System.Web.HttpUtility.HtmlEncode(Eval("email") == null ? "-" : Eval("email").ToString()) %>
            </a>
          </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField DataField="title" HeaderText="Title" SortExpression="title" />
        <asp:TemplateField HeaderText="Remark">
          <ItemTemplate>
            <div style="white-space:pre-wrap;"><%# Truncate(Eval("remark")) %></div>
          </ItemTemplate>
        </asp:TemplateField>
      </Columns>
    </asp:GridView>
  </div>
</asp:Content>
