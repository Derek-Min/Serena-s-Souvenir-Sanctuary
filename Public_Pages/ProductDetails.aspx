<%@ Page Title="" Language="C#" MasterPageFile="~/MaterPages/Site.master"
    AutoEventWireup="true" CodeFile="ProductDetails.aspx.cs" Inherits="Public_Pages_ProductDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <div class="container py-4">
    <asp:FormView ID="productView" runat="server">
      <ItemTemplate>
        <div class="row g-4">
          <div class="col-md-7">
            <div class="ratio ratio-4x3">
              <asp:Image ID="imgProduct" runat="server"
                         CssClass="image-cover rounded shadow"
                         AlternateText="Product image"
                         ImageUrl='<%# ResolveUrl("/images/products/") + Eval("ImageFileName") %>' />
            </div>
          </div>

          <div class="col-md-5">
            <h2 class="section-title"><%# Eval("name") %></h2>
            <p class="lead mb-1">RM <%# Eval("price", "{0:F2}") %></p>
            <p>Available: <%# Eval("quantity") %></p>

            <div class="input-group mb-3" style="max-width:200px;">
              <span class="input-group-text">Qty</span>
              <asp:TextBox ID="txtQty" runat="server" CssClass="form-control" Text="1" />
            </div>

            <asp:Button ID="btnAddToCart" runat="server"
                        CssClass="btn btn-primary"
                        Text="Add to Cart"
                        OnClick="btnAddToCart_Click" />
            <asp:Label ID="lblStatus" runat="server" CssClass="ms-3" />
          </div>
        </div>
      </ItemTemplate>
    </asp:FormView>
  </div>
</asp:Content>
