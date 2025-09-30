<%@ Page Title="" Language="C#" MasterPageFile="~/MaterPages/Site.master"
    AutoEventWireup="true" CodeFile="Products.aspx.cs" Inherits="Public_Pages_Products" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        /* ==== GRID / EQUAL HEIGHT ==== */
.container .row > [class*="col-"] {
    display: flex;
}

    .container .row > [class*="col-"] .product-card {
        flex: 1 1 auto;
    }

/* ==== CARD ==== */
.product-card {
    border: 1px solid #e9ecef;
    border-radius: 12px;
    background: #fff;
    overflow: hidden;
    display: flex !important;
    flex-direction: column;
    transition: transform .2s ease, box-shadow .2s ease;
}

    .product-card:hover {
        transform: translateY(-3px);
        box-shadow: 0 10px 22px rgba(0,0,0,.08);
    }

/* ==== IMAGE BOX (ratio + fallback, no markup changes) ==== */
.product-image {
    position: relative !important;
    background: #f7f7f7;
    cursor: pointer;
    /* modern browsers keep a consistent 4:3 box */
    aspect-ratio: 4 / 3;
}
/* fallback for older browsers */
@supports not (aspect-ratio: 4 / 3) {
    .product-image::before {
        content: "";
        display: block;
        padding-top: 75%; /* 4:3 ratio */
    }
}

/* make the ASP:Image fill the box no matter what inline attrs it has */
.product-image .product-img {
    position: absolute !important;
    inset: 0 !important;
    width: 100% !important;
    height: 100% !important;
    object-fit: cover !important; /* use 'contain' if you prefer letterbox */
    display: block !important;
}

/* keep placeholder centered (will still be hidden by your inline style) */
.product-image .placeholder-image {
    position: absolute;
    inset: 0;
    display: none; /* your markup sets this inline */
    align-items: center;
    justify-content: center;
    font-size: 52px;
    color: #c7c7c7;
}

/* ==== BADGE ==== */
.product-image .stock-badge {
    position: absolute !important;
    top: 10px;
    left: 10px;
    padding: 4px 10px;
    border-radius: 999px;
    font-size: 12px;
    font-weight: 600;
    background: #212529;
    color: #fff;
    pointer-events: none;
}

/* ==== BODY ==== */
.product-info {
    padding: 14px 16px;
    display: flex;
    flex-direction: column;
    gap: 8px;
}

/* clamp long names/descriptions so cards line up */
.product-title {
    color: #111;
    text-decoration: none;
    font-weight: 600;
    font-size: 1.05rem;
    display: -webkit-box;
    -webkit-line-clamp: 2;
    -webkit-box-orient: vertical;
    overflow: hidden;
}

    .product-title:hover {
        text-decoration: underline;
        color: #0d6efd;
    }

.product-price {
    font-weight: 700;
    color: #333;
}

.product-description {
    color: #666;
    font-size: .95rem;
    line-height: 1.35;
    display: -webkit-box;
    -webkit-line-clamp: 3; /* keep heights consistent */
    -webkit-box-orient: vertical;
    overflow: hidden;
    min-height: 3.9em; /* reserve space ~3 lines */
}

/* ==== BUTTON ==== */
.btn.btn-cart {
    margin-top: auto;
    background: #0d6efd;
    border: none;
    color: #fff;
    border-radius: 6px;
    padding: 8px 12px;
    transition: background .2s ease, box-shadow .2s ease;
}

    .btn.btn-cart:hover:enabled {
        background: #0b5ed7;
        box-shadow: 0 6px 14px rgba(13,110,253,.25);
    }

    .btn.btn-cart:disabled {
        background: #c9c9c9 !important;
        color: #fff !important;
        cursor: not-allowed;
    }
    </style>

  <!-- Message panel -->
  <asp:Panel ID="pnlMessage" runat="server" CssClass="mb-4 alert" Visible="false">
    <asp:Literal ID="litMessage" runat="server" />
  </asp:Panel>

  <div class="container">
    <div class="row">
      <asp:Repeater ID="rptProducts" runat="server" OnItemDataBound="rptProducts_ItemDataBound">
        <ItemTemplate>
          <div class="col-lg-4 col-md-6 mb-4">
            <div class="product-card d-flex flex-column">

             


              <a class="product-image d-block"
                 href='<%# ResolveUrl("~/Public_Pages/ProductDetails.aspx?id=" + Eval("ProductId")) %>'>
                <asp:Image ID="imgProduct" runat="server"
                  AlternateText='<%# Eval("ProductName") %>'
                  CssClass="product-img" />
                <span class='stock-badge <%# Eval("StockBadgeClass") %>'><%# Eval("StockStatus") %></span>
              </a>

              <div class="product-info">
                <a class="product-title"
                   href='<%# ResolveUrl("~/Public_Pages/ProductDetails.aspx?id=" + Eval("ProductId")) %>'>
                  <%# Eval("ProductName") %>
                </a>
                <div class="product-price">RM <%# Eval("Price", "{0:F2}") %></div>
                <div class="product-description"><%# Eval("Description") %></div>

                <asp:Button ID="btnAddToCart" runat="server"
                  Text='<%# (bool)Eval("IsInStock") ? "Add to Cart" : "Out of Stock" %>'
                  CssClass="btn btn-cart"
                  Enabled='<%# Eval("IsInStock") %>'
                  CommandName="AddToCart"
                  CommandArgument='<%# Eval("ProductId") %>'
                  OnCommand="btnAddToCart_Command" /> 

              </div>

            </div>
          </div>
        </ItemTemplate>
      </asp:Repeater>

      <asp:Panel ID="pnlNoProducts" runat="server" Visible="false" CssClass="alert alert-info mt-3">
        No products found.
      </asp:Panel>
    </div>
  </div>
</asp:Content>
