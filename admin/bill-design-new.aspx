<%@ Page Language="C#" AutoEventWireup="true" CodeFile="bill-design-new.aspx.cs" Inherits="admin_bill_design_new" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <meta http-equiv="x-ua-compatible" content="ie=edge">

    <title>Hotel Lake View Grand</title>

    <link rel="shortcut icon" href="https://thefurnituremart.digitalbull.in/favicon.ico">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" />

    <link rel="stylesheet" href="assets/plugins/fontawesome-free/css/all.min.css">

    <link rel="stylesheet" href="assets/plugins/overlayScrollbars/css/OverlayScrollbars.min.css">

    <link rel="stylesheet" href="assets/dist/css/adminlte.min.css">
    <link href="assets/dist/css/custom.css" rel="stylesheet" />
    <link rel="stylesheet" href="assets/plugins/summernote/summernote-bs4.css">

    <link href="https://fonts.googleapis.com/css?family=Source+Sans+Pro:300,400,400i,700" rel="stylesheet">
    <link href="https://fonts.googleapis.com/css?family=Poppins:400,500,500i,600,600i,700&display=swap" rel="stylesheet">

    <link rel="stylesheet" href="https://use.fontawesome.com/releases/v5.7.1/css/all.css" integrity="sha384-fnmOCqbTlWIlj8LyTjo7mOUStjsKC4pOpQbqyi7RrhN7udi9RwhKkMHpvLbHG9Sr" crossorigin="anonymous" />

    <script src="assets/plugins/jquery/jquery.min.js"></script>

    <link media="screen" rel="stylesheet" type="text/css" href="https://cdnjs.cloudflare.com/ajax/libs/toastr.js/latest/css/toastr.css" />
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/toastr.js/2.0.1/js/toastr.js"></script>
    <script src="assets/custom-toast.js"></script>

    <script src="assets/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <link href="assets/plugins/datatables-bs4/css/dataTables.bootstrap4.css" rel="stylesheet" />

    <link rel="stylesheet" href="assets/plugins/select2/css/select2.min.css">
    <link rel="stylesheet" href="assets/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css">

    <!-- DataTables -->
    <script src="assets/plugins/datatables/jquery.dataTables.js"></script>
    <script src="assets/plugins/datatables-bs4/js/dataTables.bootstrap4.js"></script>

    <script type="text/javascript" src="//cdn.jsdelivr.net/jquery/1/jquery.min.js"></script>
    <%--<link media="screen" rel="stylesheet" type="text/css" href="//cdnjs.cloudflare.com/ajax/libs/toastr.js/latest/css/toastr.css" />
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/toastr.js/2.0.1/js/toastr.js"></script>--%>

    <script type="text/javascript">
        function showpop1(msg, title) {
            toastr.options = {
                "closeButton": false,
                "debug": false,
                "newestOnTop": false,
                "progressBar": true,
                "positionClass": "toast-bottom-left",
                "preventDuplicates": true,
                "onclick": null,
                "showDuration": "300",
                "hideDuration": "1000",
                "timeOut": "12000",
                "extendedTimeOut": "1000",
                "showEasing": "swing",
                "hideEasing": "linear",
                "showMethod": "fadeIn",
                "hideMethod": "fadeOut"
            }
            // toastr['success'](msg, title);
            var d = Date();
            toastr.warning(msg, title);
            return false;
        }
    </script>

    <%--for chatprocess of client--%>
    <script type="text/javascript">
        function showpop5(msg, title) {
            toastr.options = {
                "closeButton": false,
                "debug": false,
                "newestOnTop": false,
                "progressBar": true,
                "positionClass": "toast-top-left",
                "preventDuplicates": true,
                "onclick": null,
                "showDuration": "300",
                "hideDuration": "1000",
                "timeOut": "12000",
                "extendedTimeOut": "1000",
                "showEasing": "swing",
                "hideEasing": "linear",
                "showMethod": "fadeIn",
                "hideMethod": "fadeOut"
            }
            // toastr['success'](msg, title);
            var d = Date();
            toastr.success(msg, title);
            return false;
        }
    </script>

    <%--for chat process of consultant--%>
    <script type="text/javascript">
        function showpop6(msg, title) {
            toastr.options = {
                "closeButton": false,
                "debug": false,
                "newestOnTop": false,
                "progressBar": true,
                "positionClass": "toast-bottom-left",
                "preventDuplicates": true,
                "onclick": null,
                "showDuration": "300",
                "hideDuration": "1000",
                "timeOut": "12000",
                "extendedTimeOut": "1000",
                "showEasing": "swing",
                "hideEasing": "linear",
                "showMethod": "fadeIn",
                "hideMethod": "fadeOut"
            }
            // toastr['success'](msg, title);
            var d = Date();
            toastr.error(msg, title);
            return false;
        }
    </script>

    <script type="text/javascript">
        $(function () {
            //Initialize Select2 Elements
            $('.select2').select2({
                theme: 'bootstrap4'
            })
        });

        function pageLoad(sender, args) {
            $(function () {
                //Initialize Select2 Elements
                $('.select2').select2({
                    theme: 'bootstrap4'
                })

            });
        }
    </script>

    <style>
        .dt-buttons {
            display: inline-block;
            padding-top: 5px;
            margin-bottom: 15px;
            position: absolute;
        }

            .dt-buttons .dt-button {
                padding: 2px 10px;
                border-radius: 4px;
                background: #ff8a65;
                color: #ffffff;
                margin-right: 3px;
                text-decoration: none;
            }

        .bg-color {
            background-color: #ffc107;
            color: #1f2d3d;
        }
    </style>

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

        @media print {
            .no-print, .no-print * {
                display: none !important;
            }
        }
    </style>

    <style>
        table, th, td {
            border: 1px solid black;
            border-collapse: collapse;
        }
    </style>

    <link href="assets/jquery-ui-1.12.1/jquery-ui.css" rel="stylesheet" type="text/css" />
    <link href="assets/dist/css/custom.css" rel="stylesheet" />

</head>

<body>
    <form id="form1" runat="server">

        <div class="row">
            <div class="col-4">
                <img id="logo" class="media" src="assets/logo.png" style="width: 200px; height: auto; margin-bottom: 20px;" />
            </div>
            <div class="col-8">
                <center>
                    <h1><b>HOTEL LAKE VIEW GRAND</b></h1>
                    <p>UNIT OF</p>
                    <p>JATIPURA GIRIRAJ HOTEL PVT. LTD.</p>
                    <p>CP-3, Vikalp Khand, Gomti Nagar, Lucknow, Uttar Pradesh, India</p>
                </center>
            </div>
        </div>

        <div class="row">
            <div class="col-4">
                <center>
                    <p>GSTIN No. : 09AAECJ1747L1Z8</p>
                </center>
            </div>
            <div class="col-8">
                <center>
                    <p>Mobile No. : +91-8528077764, +91-8528077761</p>
                </center>
            </div>
        </div>

        <br />

        <div class="row p-4 mt-5">

            <table>
                <tr>
                    <td><b>Bill No. :</b></td>
                    <td colspan="2">
                        <asp:Label ID="billno" runat="server"></asp:Label></td>
                    <td><b>Name :</b></td>
                    <td colspan="2">
                        <asp:Label ID="name" runat="server"></asp:Label></td>
                </tr>

                <tr>
                    <td><b>GSTIN No. :</b></td>
                    <td><asp:Label ID="gstin" runat="server"></asp:Label></td>
                    
                    <td><b>Phone :</b></td>
                    <td><asp:Label ID="phone" runat="server"></asp:Label></td>
                    
                    <td><b>No. of Person :</b></td>
                    <td><asp:Label ID="person" runat="server"></asp:Label></td>

                </tr>

                <tr>
                    <td><b>Address :</b></td>
                    <td colspan="5">
                        <asp:Label ID="address" runat="server"></asp:Label></td>
                </tr>

                <tr>
                    <td><b>Visiter Id :</b></td>
                    <td colspan="2">
                        <asp:Label ID="vid" runat="server"></asp:Label></td>
                    <td><b>Advance Date/Time :</b></td>
                    <td colspan="2">
                        <asp:Label ID="adate" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td><b>Name :</b></td>
                    <td colspan="2">
                        <asp:Label ID="name2" runat="server"></asp:Label></td>
                    <td><b>Departure Date/Time :</b></td>
                    <td colspan="2">
                        <asp:Label ID="dtime" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td><b>Nationality :</b></td>
                    <td>
                        <asp:Label ID="nationality" runat="server"></asp:Label></td>
                    <td><b>Days :</b></td>
                    <td>
                        <asp:Label ID="day" runat="server"></asp:Label></td>
                    <td><b>Checkout :</b></td>
                    <td>
                        <asp:Label ID="checkout" runat="server"></asp:Label></td>

                </tr>

            </table>

        </div>

        <br />

        <div style="margin: 30px;">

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
                                            <asp:Label ID="txtrno" runat="server" Text='<%# Eval("room") %>'></asp:Label>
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
                        <th colspan="3" class="total text">Basic Amount</th>
                        <th class="total price">
                            <asp:Label runat="server" ID="basic_value">0.00</asp:Label></th>
                    </tr>
                    <tr>
                        <th colspan="3" class="total text">CGST</th>
                        <th class="total price">
                            <asp:Label runat="server" ID="cgst">0.00</asp:Label></th>
                    </tr>
                    <tr>
                        <th colspan="3" class="total text">SGST</th>
                        <th class="total price">
                            <asp:Label runat="server" ID="sgst">0.00</asp:Label></th>
                    </tr>
                    <tr>
                        <th colspan="3" class="total text">Restona Amount</th>
                        <th class="total price">
                            <asp:Label runat="server" ID="restona">0.00</asp:Label></th>
                    </tr>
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

        </div>


    </form>
</body>
</html>
