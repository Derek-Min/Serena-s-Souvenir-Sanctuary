<%@ Page Title="" Language="C#" MasterPageFile="~/MaterPages/Site.master"
    AutoEventWireup="true" CodeFile="Cart.aspx.cs" Inherits="Member_Cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <div class="container py-4">
    <h2 class="section-title">My Cart</h2>

    <asp:GridView ID="gvCart" runat="server" AutoGenerateColumns="False" CssClass="table table-striped"
        DataKeyNames="ProductId"
        OnRowEditing="gvCart_RowEditing"
        OnRowCancelingEdit="gvCart_RowCancelingEdit"
        OnRowUpdating="gvCart_RowUpdating"
        OnRowDeleting="gvCart_RowDeleting">

      <Columns>
        <asp:BoundField DataField="ProductName" HeaderText="Product" ReadOnly="True" />
        <asp:BoundField DataField="Price" HeaderText="Unit Price" DataFormatString="RM {0:F2}" HtmlEncode="False" ReadOnly="True" />
        <asp:BoundField DataField="Quantity" HeaderText="Qty" />
        <asp:TemplateField HeaderText="Total">
          <ItemTemplate><%# string.Format("RM {0:F2}", ((decimal)Eval("Price") * (int)Eval("Quantity"))) %></ItemTemplate>
        </asp:TemplateField>
        <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
      </Columns>
    </asp:GridView>

    <div class="d-flex justify-content-between">
      <asp:Label ID="lblTotal" runat="server" CssClass="fs-5 fw-semibold"></asp:Label>
      <asp:HyperLink ID="lnkCheckout" runat="server" CssClass="btn btn-success"
                     NavigateUrl="~/Member/Checkout.aspx" Text="Checkout" />
    </div>
  </div>
</asp:Content>
