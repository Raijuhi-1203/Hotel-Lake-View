<%@ Page Title="" Language="C#" MasterPageFile="~/admin/admin.master" AutoEventWireup="true" CodeFile="dashboard.aspx.cs" Inherits="auth_dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <style>
        .srvc-ico {
            height: 30px;
            border-radius: 5px;
            background: #f5f5f9;
            padding: 5px;
        }
    </style>

    <style>
        .table td, .table th {
            padding: 0.3rem !important;
            vertical-align: top;
            border-top: 1px solid #dee2e6;
            font-size: 13px !important;
        }

        .pagination-ys {
            /*display: inline-block;*/
            padding-left: 0;
            margin: 20px 0;
            border-radius: 4px;
        }

            .pagination-ys table > tbody > tr > td {
                display: inline;
            }

                .pagination-ys table > tbody > tr > td > a,
                .pagination-ys table > tbody > tr > td > span {
                    position: relative;
                    float: left;
                    padding: 8px 12px;
                    line-height: 1.42857143;
                    text-decoration: none;
                    color: #dd4814;
                    background-color: #ffffff;
                    border: 1px solid #dddddd;
                    margin-left: -1px;
                }

                .pagination-ys table > tbody > tr > td > span {
                    position: relative;
                    float: left;
                    padding: 8px 12px;
                    line-height: 1.42857143;
                    text-decoration: none;
                    margin-left: -1px;
                    z-index: 2;
                    color: #aea79f;
                    background-color: #f5f5f5;
                    border-color: #dddddd;
                    cursor: default;
                }

                .pagination-ys table > tbody > tr > td:first-child > a,
                .pagination-ys table > tbody > tr > td:first-child > span {
                    margin-left: 0;
                    border-bottom-left-radius: 4px;
                    border-top-left-radius: 4px;
                }

                .pagination-ys table > tbody > tr > td:last-child > a,
                .pagination-ys table > tbody > tr > td:last-child > span {
                    border-bottom-right-radius: 4px;
                    border-top-right-radius: 4px;
                }

                .pagination-ys table > tbody > tr > td > a:hover,
                .pagination-ys table > tbody > tr > td > span:hover,
                .pagination-ys table > tbody > tr > td > a:focus,
                .pagination-ys table > tbody > tr > td > span:focus {
                    color: #97310e;
                    background-color: #eeeeee;
                    border-color: #dddddd;
                }
    </style>

    <style>
        .video {
            margin: 5px;
            padding: 10px;
            /*height:150px;*/
            width: 100%;
        }
    </style>

    <div class="alert" id="alert_container"></div>

    <section class="content">
        <div class="container-fluid">

            <div class="row">

                <div class="col-lg-3">
                    <div class="small-box " style="background: #8392ab !important;">
                        <div class="inner">
                            <h3>
                                <asp:Label ID="lbltotalcollection" runat="server" ForeColor="White" Text="0"></asp:Label>
                            </h3>
                            <p style="color: white">Total Collection</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-exclamation-triangle"></i>
                        </div>
                    </div>
                </div>

                <div class="col-lg-3">
                    <div class="small-box " style="background: #faae42 !important;">
                        <div class="inner">
                            <h3>
                                <asp:Label ID="lbltotalbill" runat="server" ForeColor="White" Text="0"></asp:Label>
                            </h3>
                            <p style="color: white">Total Bill</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-archive"></i>
                        </div>
                    </div>
                </div>

                <div class="col-lg-3">
                    <div class="small-box " style="background: #2dce89 !important;">
                        <div class="inner">
                            <h3>
                                <asp:Label ID="lblrestaurent" runat="server" ForeColor="White" Text="0"></asp:Label>
                            </h3>
                            <p style="color: white">Total Resturent</p>
                        </div>
                        <div class="icon">
                            <i class="fas fa-hamburger"></i>
                        </div>

                    </div>
                </div>

                <div class="col-lg-3">
                    <div class="small-box " style="background: #0083ff !important;">
                        <div class="inner">
                            <h3>
                                <asp:Label ID="lbllodging" runat="server" ForeColor="White" Text="0"></asp:Label>
                            </h3>
                            <p style="color: white">Total Lodging</p>
                        </div>
                        <div class="icon">
                            <i class="far fa-building"></i>
                        </div>

                    </div>
                </div>

            </div>

            <b>
                <asp:Label runat="server" ForeColor="Black" Text="Restaurent Table"></asp:Label></b>
            <br />

            <div class="row">

                <asp:Repeater ID="rptbinddata" runat="server" OnItemDataBound="rptbinddata_ItemDataBound" OnItemCommand="rptbinddata_ItemCommand">
                    <ItemTemplate>

                        <div class="col-lg-1">
                            <div class="small-box" style="background: #2dce89 !important;">
                                <div class="inner">
                                    <p style="color: white">
                                        <center>
                                            <asp:Label runat="server" ForeColor="White"><%# Eval("tableno") %></asp:Label>
                                            <hr style="background-color: white;" />
                                            <asp:Label runat="server" ForeColor="White">₹ <%# Eval("total") %></asp:Label>
                                        </center>
                                    </p>
                                </div>
                            </div>
                        </div>

                    </ItemTemplate>
                </asp:Repeater>

            </div>

            <div class="card card-danger">

                <div class="card-header">
                    <h3 class="card-title">Pending KOT List</h3>
                </div>

                <div class="card-body">

                    <div class="row">

                        <div class="col-md-12">

                            <div class="table-responsive">

                                <asp:GridView ID="grdproducts" AutoGenerateColumns="false" ShowHeader="true" ShowFooter="False" class="table table-bordered table-striped gvv" runat="server" CellPadding="15" AllowPaging="True" OnPageIndexChanging="grdproducts_PageIndexChanging" PageSize="30" AllowSorting="True" PagerSettings-Position="Bottom" OnRowDataBound="grdproducts_RowDataBound">
                                    <Columns>

                                        <asp:TemplateField HeaderText="Bill No.">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("billno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="KOT No.">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("kotno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Table">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("tableno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Waiter">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("waiter") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Total (₹)">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("total") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <a class="btn btn-danger" href="generate-bill.aspx?ref=<%# Eval("kotno") %>" title="Generate Bill">Generate Bill</a> | 
                                                <a class="btn btn-primary" href="view-bill.aspx?ref=<%# Eval("kotno") %>" title="View Bill">View Bill</a>

                                            </ItemTemplate>
                                        </asp:TemplateField>


                                    </Columns>
                                    <PagerStyle CssClass="pagination-ys" />
                                </asp:GridView>

                            </div>

                        </div>
                    </div>


                </div>
            </div>

            <div class="row">

                <div class="col-md-6">
                    <b>
                        <asp:Label runat="server" ForeColor="Black" Text="Free  Room List"></asp:Label>
                    </b>
                    <br />
                    <br />

                    <div class="row">

                        <asp:Repeater ID="Repeater1" runat="server" OnItemDataBound="Repeater1_ItemDataBound" OnItemCommand="Repeater1_ItemCommand">
                            <ItemTemplate>

                                <div class="small-box" style="background: #c31364 !important; width: 50px; height: 50px; margin: 5px;">
                                    <div class="inner">
                                        <center>
                                            <p style="color: white; text-align: center;">
                                                <asp:Label runat="server" ForeColor="White"><%# Eval("room") %></asp:Label>
                                                <%--<hr style="background-color:white;" />
                                            <asp:Label runat="server" ForeColor="White" style="font-size:15px;">Checkout : <%# Eval("checkout") %></asp:Label>--%>
                                            </p>
                                        </center>
                                    </div>
                                </div>


                            </ItemTemplate>
                        </asp:Repeater>

                    </div>
                </div>

                <div class="col-md-6">
                    <b>
                        <asp:Label runat="server" ForeColor="Black" Text="Reserve Room List"></asp:Label>
                    </b>
                    <br />
                    <br />

                    <div class="row">

                        <asp:Repeater ID="rptbindresrv" runat="server" OnItemDataBound="rptbindresrv_ItemDataBound" OnItemCommand="rptbindresrv_ItemCommand">
                            <ItemTemplate>

                                <div class="small-box" style="background: #959394 !important; width: 50px; height: 50px; margin: 5px;">
                                    <div class="inner">
                                        <center>
                                            <p style="color: white; text-align: center;">
                                                <asp:Label runat="server" ForeColor="White"><%# Eval("room") %></asp:Label>

                                            </p>
                                        </center>
                                    </div>
                                </div>


                            </ItemTemplate>
                        </asp:Repeater>

                    </div>
                </div>

            </div>

            <div class="card card-primary">

                <div class="card-header">
                    <h3 class="card-title">Booking Report</h3>
                </div>

                <div class="card-body">

                    <div class="row">

                        <div class="col-md-12">

                            <div class="table-responsive">

                                <asp:GridView ID="GridView1" AutoGenerateColumns="false" ShowHeader="true" ShowFooter="False" class="table table-bordered table-striped gvv" runat="server" CellPadding="15" AllowPaging="True" OnPageIndexChanging="grdproducts_PageIndexChanging" PageSize="30" AllowSorting="True" PagerSettings-Position="Bottom" OnRowDataBound="grdproducts_RowDataBound">
                                    <Columns>

                                        <asp:TemplateField HeaderText="Sr. No.">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("sno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Name">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("cust_name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Night">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("night") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Room No.">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("roomno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Type">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("room_type") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Rate">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("room_rate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Net Total">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("total") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Discount">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("discount") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Total Payble">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("net_total") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Advance">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("advance") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <a class="link-success" href="add-advance.aspx?ref=<%# Eval("sno") %>" target="_blank" title="Advance"><i class="fa fa-plus-circle"></i></a> | 
                                                <a class="link-danger" href="master-bill.aspx?ref=<%# Eval("sno") %>" target="_blank" title="Bill"><i class="fa fa-address-book"></i></a>
                                                
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <PagerStyle CssClass="pagination-ys" />
                                </asp:GridView>

                            </div>
                        </div>
                    </div>
                </div>
            </div>


            
            <div class="card card-primary">

                <div class="card-header">
                    <h3 class="card-title">Pending Report</h3>
                </div>

                <div class="card-body">

                    <div class="row">

                        <div class="col-md-12">

                            <div class="table-responsive">

                                <asp:GridView ID="GridView2" AutoGenerateColumns="false" ShowHeader="true" ShowFooter="False" class="table table-bordered table-striped gvv" runat="server" CellPadding="15" AllowPaging="True" OnPageIndexChanging="grdproducts_PageIndexChanging" PageSize="30" AllowSorting="True" PagerSettings-Position="Bottom" OnRowDataBound="grdproducts_RowDataBound">
                                    <Columns>

                                        <asp:TemplateField HeaderText="Sr. No.">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("sno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Name">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("cust_name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Night">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("night") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Room No.">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("roomno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Type">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("room_type") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Rate">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("room_rate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Net Total">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("total") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Discount">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("discount") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Total Payble">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("net_total") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Advance">
                                            <ItemTemplate>
                                                <asp:Label ID="txtrole" runat="server" Text='<%# Eval("advance") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <a class="link-success" href="add-advance.aspx?ref=<%# Eval("sno") %>" target="_blank" title="Advance"><i class="fa fa-plus-circle"></i></a> | 
                                                <a class="link-danger" href="master-bill.aspx?ref=<%# Eval("sno") %>" target="_blank" title="Bill"><i class="fa fa-address-book"></i></a>
                                                
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <PagerStyle CssClass="pagination-ys" />
                                </asp:GridView>

                            </div>
                        </div>
                    </div>
                </div>
            </div>


        </div>
    </section>

    <br />
</asp:Content>

