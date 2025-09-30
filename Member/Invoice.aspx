<%@ Page Title="" Language="C#" MasterPageFile="~/MaterPages/Site.master" AutoEventWireup="true" CodeFile="Invoice.aspx.cs" Inherits="Member_Invoice" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <style>
    .invoice-card { background:#fff; border-radius:16px; padding:24px; box-shadow:0 6px 24px rgba(0,0,0,.06); }
    .inv-head { display:flex; justify-content:space-between; align-items:flex-start; margin-bottom:16px; }
    .muted { color:#6c757d; }
    table.inv { width:100%; border-collapse:collapse; margin-top:12px; }
    table.inv th, table.inv td { padding:10px 8px; border-bottom:1px solid #eee; }
    table.inv th { text-align:left; }
    .totals { margin-top:12px; text-align:right; }
    .no-print { margin-bottom:16px; }
    @media print {
      .no-print, header, nav, footer { display:none !important; }
      .invoice-card { box-shadow:none; border:none; }
      body { background:#fff; }
    }
  </style>

  <div class="container py-4">
    <div class="no-print">
      <asp:HyperLink ID="lnkBack" runat="server" NavigateUrl="~/Member/Order_status.aspx" CssClass="btn btn-outline-secondary">Back</asp:HyperLink>
      <asp:Button ID="btnPrint" runat="server" CssClass="btn btn-primary ms-2" Text="Print" OnClientClick="window.print(); return false;" />
    </div>

    <div class="invoice-card">
      <div class="inv-head">
        <div>
          <h3>Invoice <asp:Label ID="lblOrderNo" runat="server" /></h3>
          <div class="muted">Date: <asp:Label ID="lblOrderDate" runat="server" /></div>
          <div class="muted">Payment: <asp:Label ID="lblPayment" runat="server" /></div>
        </div>
        <div>
          <strong>Serena’s Souvenir Sanctuary</strong><br />
          Kuala Lumpur · Fast delivery nationwide
        </div>
      </div>

      <h5>Bill To</h5>
      <div class="mb-2">
        <asp:Label ID="lblCustomerName" runat="server" /><br />
        <asp:Label ID="lblAddress" runat="server" /><br />
        <asp:Label ID="lblCityPostal" runat="server" /><br />
        <span class="muted">Email:</span> <asp:Label ID="lblEmail" runat="server" /> ·
        <span class="muted">Phone:</span> <asp:Label ID="lblPhone" runat="server" />
      </div>

      <table class="inv">
        <thead>
          <tr>
            <th style="width:55%;">Item</th>
            <th style="width:15%;">Qty</th>
            <th style="width:15%;">Unit Price</th>
            <th style="width:15%;">Line Total</th>
          </tr>
        </thead>
        <tbody>
          <asp:Repeater ID="repItems" runat="server">
            <ItemTemplate>
              <tr>
                <td><%# Eval("product_name") %></td>
                <td><%# Eval("quantity") %></td>
                <td>RM <%# string.Format("{0:0.00}", Eval("unit_price")) %></td>
                <td>RM <%# string.Format("{0:0.00}", Eval("line_total")) %></td>
              </tr>
            </ItemTemplate>
          </asp:Repeater>
        </tbody>
      </table>

      <div class="totals">
        <div><strong>Subtotal:</strong> RM <asp:Label ID="lblSubTotal" runat="server" /></div>
        <%-- add shipping/discount if you have them --%>
        <div style="font-size:1.2rem; margin-top:6px;"><strong>Total:</strong> RM <asp:Label ID="lblGrandTotal" runat="server" /></div>
      </div>
    </div>

    <asp:Label ID="lblError" runat="server" CssClass="text-danger mt-3"></asp:Label>
  </div>
</asp:Content>

