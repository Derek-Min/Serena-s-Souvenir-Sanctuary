<%@ Page Title="Order Logs"
    Language="C#"
    MasterPageFile="~/MaterPages/Site.master"
    AutoEventWireup="true"
    CodeFile="OrderLogs.aspx.cs"
    Inherits="Admin_OrderLogs" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

  <h1>Order Logs</h1>
  <asp:Label ID="lblAdmin" runat="server" EnableViewState="false" />

  <asp:GridView ID="gvOrders" runat="server"
      AutoGenerateColumns="False"
      DataKeyNames="id"
      OnRowCommand="gvOrders_RowCommand"
      OnRowDataBound="gvOrders_RowDataBound"
      CssClass="table table-striped">
    <Columns>
      <asp:BoundField DataField="id" HeaderText="Order #" />
      <asp:BoundField DataField="order_date" HeaderText="Ordered" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
      <asp:BoundField DataField="customer_email" HeaderText="Customer Email" />
      <asp:BoundField DataField="payment_type" HeaderText="Payment" />
      <asp:BoundField DataField="quantity" HeaderText="Items" />
      <asp:BoundField DataField="total_amount" HeaderText="Total (MYR)" DataFormatString="{0:0.00}" />
      <asp:TemplateField HeaderText="Status">
        <ItemTemplate>
          <asp:DropDownList ID="ddlStatus" runat="server">
            <asp:ListItem>Pending</asp:ListItem>
            <asp:ListItem>Paid</asp:ListItem>
            <asp:ListItem>Shipped</asp:ListItem>
            <asp:ListItem>Completed</asp:ListItem>
            <asp:ListItem>Cancelled</asp:ListItem>
          </asp:DropDownList>
          <asp:LinkButton ID="btnSaveStatus" runat="server" CommandName="saveStatus"
              CommandArgument='<%# Eval("id") %>' Text="Save" CssClass="btn btn-sm btn-primary ms-2" />
        </ItemTemplate>
      </asp:TemplateField>
      <asp:TemplateField>
        <ItemTemplate>
          <asp:LinkButton ID="btnViewItems" runat="server" CommandName="viewItems"
              CommandArgument='<%# Eval("id") %>' Text="View Items" CssClass="btn btn-sm btn-secondary" />
        </ItemTemplate>
      </asp:TemplateField>
    </Columns>
  </asp:GridView>

  <asp:Panel ID="pnlItems" runat="server" Visible="true" CssClass="mt-4">
    <h3>Items for Order #<asp:Literal ID="litOrderId" runat="server" /></h3>
   <asp:GridView ID="gvItems" runat="server"
    AutoGenerateColumns="False"
    CssClass="table table-bordered"
    ShowFooter="True">
  <Columns>
    <asp:BoundField DataField="product_name" HeaderText="Product" />
    <asp:BoundField DataField="unit_price"   HeaderText="Unit Price" DataFormatString="{0:0.00}" />
    <asp:BoundField DataField="quantity"     HeaderText="Qty" />
    <asp:BoundField DataField="line_total"   HeaderText="Total price" DataFormatString="{0:0.00}" />
  </Columns>
</asp:GridView>


  </asp:Panel>

</asp:Content>
