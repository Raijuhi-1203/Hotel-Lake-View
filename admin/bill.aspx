<%@ Page Language="C#" AutoEventWireup="true" CodeFile="bill.aspx.cs" Inherits="admin_bill" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <style>
        body {
            margin: 0;
            padding: 0;
            font-family: 'PT Sans', sans-serif;
        }

        @page {
            size: 2.8in 11in;
            margin-top: 0cm;
            margin-left: 0cm;
            margin-right: 0cm;
        }

        table {
            width: 100%;
        }

        tr {
            width: 100%;
        }

        h1 {
            text-align: center;
            vertical-align: middle;
        }

        #logo {
            width: 60%;
            text-align: center;
            -webkit-align-content: center;
            align-content: center;
            padding: 5px;
            margin: 2px;
            display: block;
            margin: 0 auto;
        }

        header {
            width: 100%;
            text-align: center;
            -webkit-align-content: center;
            align-content: center;
            vertical-align: middle;
        }

        .items thead {
            text-align: center;
        }

        .center-align {
            text-align: center;
        }

        .bill-details td {
            font-size: 12px;
        }

        .receipt {
            font-size: medium;
        }

        .items .heading {
            font-size: 12.5px;
            text-transform: uppercase;
            border-top: 1px solid black;
            margin-bottom: 4px;
            border-bottom: 1px solid black;
            vertical-align: middle;
        }

        .items thead tr th:first-child,
        .items tbody tr td:first-child {
            width: 47%;
            min-width: 47%;
            max-width: 47%;
            word-break: break-all;
            text-align: left;
        }

        .items td {
            font-size: 12px;
            text-align: right;
            vertical-align: bottom;
        }

        .price::before {
            content: "\20B9";
            font-family: Arial;
            text-align: right;
        }

        .sum-up {
            text-align: right !important;
        }

        .total {
            font-size: 13px;
            border-top: 1px dashed black !important;
            border-bottom: 1px dashed black !important;
        }

            .total.text, .total.price {
                text-align: right;
            }

                .total.price::before {
                    content: "\20B9";
                }

        .line {
            border-top: 1px solid black !important;
        }

        .heading.rate {
            width: 20%;
        }

        .heading.amount {
            width: 25%;
        }

        .heading.qty {
            width: 5%
        }

        p {
            padding: 1px;
            margin: 0;
        }

        section, footer {
            font-size: 12px;
        }
    </style>
</head>

<body style="padding: 10px;">
    <form id="form1" runat="server">

        <header>
            <div id="logo" class="media" data-src="logo.png" src="./logo.png"></div>
        </header>

        <center>
            <h2>Little Hotelier</h2>
            <p>3rd floor, Mobile Plaza, Golghar, Gorakhpur, U.P. - 273001</p>
            <%--<h4>Booking Receipt</h4>--%>
        </center>

        <br />

        <table class="bill-details">
            <tbody>
                <tr style="margin-top: 25px;">
                    <th class="center-align" colspan="2"><span class="receipt">Booking Receipt</span></th>
                </tr>
            </tbody>
        </table>

        <br />

        <div class="row">

            <div class="col-md-12">

                <div class="table-responsive">

                    <asp:GridView ID="grdproducts" AutoGenerateColumns="false" ShowHeader="true" ShowFooter="False" class="table table-bordered table-striped gvv" runat="server" CellPadding="15" AllowPaging="True" OnPageIndexChanging="grdproducts_PageIndexChanging" PageSize="30" AllowSorting="True" PagerSettings-Position="Bottom" OnRowDataBound="grdproducts_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="Bill No.">
                                <ItemTemplate>
                                    <center>
                                        <asp:Label ID="txtsrno" runat="server" Text='<%# Eval("sno") %>'></asp:Label>
                                    </center>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Room No.">
                                <ItemTemplate>
                                    <center>
                                        <asp:Label ID="txtrno" runat="server" Text='<%# Eval("roomno") %>'></asp:Label>
                                    </center>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Date">
                                <ItemTemplate>
                                    <center>
                                        <asp:Label ID="txtdate" runat="server" Text='<%# Eval("advance_date") %>'></asp:Label>
                                    </center>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Amount">
                                <ItemTemplate>
                                    <center>
                                        <asp:Label ID="txtamt" runat="server" Text='<%# Eval("advance_amount") %>'></asp:Label>
                                    </center>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Customer">
                                <ItemTemplate>
                                    <center>
                                        <asp:Label ID="txtcust" runat="server" Text='<%# Eval("cust_name") %>'></asp:Label>
                                    </center>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Mobile no.">
                                <ItemTemplate>
                                    <center>
                                        <asp:Label ID="txtmob" runat="server" Text='<%# Eval("mobileno") %>'></asp:Label>
                                    </center>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Payment Mode">
                                <ItemTemplate>
                                    <center>
                                        <asp:Label ID="txtmode" runat="server" Text='<%# Eval("payment_mode") %>'></asp:Label>
                                    </center>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <PagerStyle CssClass="pagination-ys" />
                    </asp:GridView>

                </div>
            </div>
        </div>

        <table class="items" style="margin-top: 15px; padding: 10px;">

            <tbody style="padding: 10px;">
                <tr>
                    <th colspan="3" class="total text">Total Payable</th>
                    <th class="total price">
                        <asp:Label runat="server" ID="total">0.00</asp:Label></th>
                </tr>
            </tbody>

        </table>

        <footer style="text-align: start">
            <h3>Note</h3>
            <p>1. Right of Admission Reserved.</p>
            <p>2. All distiputes are Subject to Gorakhpur Jurisdiction Only.</p>
            <p>3. Management will not responsible for unavailability of Govt. Electricity Supply.</p>
            <p>4. Customer will be responsible for any damage occured in the Room.</p>
            <p>5. Checkout Time 11:00 AM.</p>
        </footer>

    </form>
</body>

</html>
