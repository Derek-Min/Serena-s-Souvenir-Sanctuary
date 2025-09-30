<%@ Page Language="C#" MasterPageFile="~/MaterPages/Site.master"
    CodeFile="Order_status.aspx.cs" Inherits="Member_Orders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <div class="container py-4">
    <h2 class="mb-3">My Orders</h2>

    <asp:Panel ID="pnlMsg" runat="server" CssClass="alert" Visible="false">
      <asp:Literal ID="litMsg" runat="server" />
    </asp:Panel>

    <asp:GridView ID="gvOrders" runat="server"
      AutoGenerateColumns="False"
      DataKeyNames="OrderId,Status"
      CssClass="table table-striped"
      OnSelectedIndexChanged="gvOrders_SelectedIndexChanged"
      OnRowCommand="gvOrders_RowCommand"
      OnRowDataBound="gvOrders_RowDataBound">

      <Columns>
        <asp:BoundField DataField="OrderId"   HeaderText="Order #" />
        <asp:BoundField DataField="CreatedAt" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
        <asp:BoundField DataField="Status"    HeaderText="Status" />
        <asp:BoundField DataField="ItemsCount" HeaderText="Items" />
        <asp:BoundField DataField="Subtotal"  HeaderText="Total" DataFormatString="RM {0:N2}" HtmlEncode="False" />

        <asp:ButtonField Text="View" CommandName="Select" ButtonType="Button">
          <ControlStyle CssClass="btn btn-sm btn-outline-primary" />
        </asp:ButtonField>

       <asp:HyperLinkField
            HeaderText=""
            Text="Print"
            DataNavigateUrlFields="OrderId"
            DataNavigateUrlFormatString="~/Member/Invoice.aspx?id={0}"
            Target="_blank">
            <ControlStyle CssClass="btn btn-sm btn-outline-secondary" />
        </asp:HyperLinkField>



        <asp:TemplateField>
          <ItemTemplate>
            <asp:LinkButton ID="btnCancel" runat="server"
                Text="Cancel"
                CommandName="CancelOrder"
                CommandArgument="<%# Container.DataItemIndex %>"
                CausesValidation="false"
                OnClientClick="return confirm('Cancel this order?');"
                CssClass="btn btn-sm btn-danger" />
          </ItemTemplate>
        </asp:TemplateField>
      </Columns>
    </asp:GridView>

    <asp:Panel ID="pnlEmpty" runat="server" CssClass="alert alert-info" Visible="false">
      You don’t have any orders yet.
    </asp:Panel>

    <asp:Panel ID="pnlOrderInfo" runat="server" CssClass="card mb-3" Visible="false">
      <div class="card-body">
        <div class="row">
          <div class="col-md-4"><strong>Customer:</strong> <asp:Literal ID="litCustName" runat="server" /></div>
          <div class="col-md-4"><strong>Phone:</strong> <asp:Literal ID="litPhone" runat="server" /></div>
        </div>
        <div class="mt-2"><strong>Address:</strong><br /><asp:Literal ID="litAddress" runat="server" /></div>
      </div>
    </asp:Panel>

    <asp:Panel ID="pnlItems" runat="server" CssClass="mt-3" Visible="false">
      <h5 class="mb-2">Order <asp:Literal ID="litOrderNo" runat="server" /></h5>
      <asp:GridView ID="gvItems" runat="server"
          CssClass="table table-sm table-bordered"
          AutoGenerateColumns="False"
          ShowFooter="true">
        <Columns>
          <asp:BoundField DataField="ProductName" HeaderText="Product" />
          <asp:BoundField DataField="Qty"         HeaderText="Qty" ItemStyle-HorizontalAlign="Right" />
          <asp:BoundField DataField="UnitPrice"   HeaderText="Unit (RM)"
                          DataFormatString="{0:F2}" HtmlEncode="False"
                          ItemStyle-HorizontalAlign="Right" />
          <asp:BoundField DataField="LineTotal"   HeaderText="Line (RM)"
                          DataFormatString="{0:F2}" HtmlEncode="False"
                          ItemStyle-HorizontalAlign="Right" />
        </Columns>
        <FooterStyle Font-Bold="true" />
      </asp:GridView>
    </asp:Panel>
  </div>
</asp:Content>
