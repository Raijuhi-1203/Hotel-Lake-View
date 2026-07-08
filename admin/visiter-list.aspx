<%@ Page Language="C#" MasterPageFile="~/admin/admin.master" AutoEventWireup="true" CodeFile="visiter-list.aspx.cs" Inherits="admin_visiter_list" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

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

    <div class="alert" id="alert_container"></div>

    <asp:Label ID="lblquery" hidden runat="server" Text=""></asp:Label>

    <section class="content">
        <div class="container-fluid">

            <div class="card card-danger">

                <div class="card-header">
                    <h3 class="card-title">Visiter List</h3>
                    <button type="button" style="margin-left:50px;float:right;" id="btnrpt" runat="server" class="btn btn-success no-print" onclick="window.print();">Print</button>
                </div>

                <div class="card-body">

                    

                    <div class="row">

                        <div class="col-md-12">

                            <div class="table-responsive">

                                <asp:GridView ID="grdproducts" AutoGenerateColumns="false" ShowHeader="true" ShowFooter="False" class="table table-bordered table-striped gvv" runat="server" CellPadding="15" AllowPaging="True" OnPageIndexChanging="grdproducts_PageIndexChanging" PageSize="30" AllowSorting="True" PagerSettings-Position="Bottom" OnRowDataBound="grdproducts_RowDataBound">
                                    <Columns>

                                        <asp:TemplateField HeaderText="Customer Sno">
                                            <ItemTemplate>
                                                <asp:Label ID="txtsno" runat="server" Text='<%# Eval("sno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Customer Name">
                                            <ItemTemplate>
                                                <asp:Label ID="txtname" runat="server" Text='<%# Eval("cust_name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        
                                        <asp:TemplateField HeaderText="Room No.">
                                            <ItemTemplate>
                                                <asp:Label ID="txtroom" runat="server" Text='<%# Eval("roomno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        
                                        <asp:TemplateField HeaderText="Arrival Date">
                                            <ItemTemplate>
                                                <asp:Label ID="txtadate" runat="server" Text='<%# Eval("arrival_date") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        
                                        <asp:TemplateField HeaderText="Arrival Time">
                                            <ItemTemplate>
                                                <asp:Label ID="txtatm" runat="server" Text='<%# Eval("arrival_time") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="CheckOut Date">
                                            <ItemTemplate>
                                                <asp:Label ID="txtchkdt" runat="server" Text='<%# Eval("departure_date") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="CheckOut Time">
                                            <ItemTemplate>
                                                <asp:Label ID="txtchktm" runat="server" Text='<%# Eval("departure_time") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <a class="link-success" href="edit-visiter.aspx?ref=<%# Eval("id") %>" title="Edit"><i class="fa fa-edit"></i></a> | 
                                                <a class="link-primary" href="visiter-details.aspx?ref=<%# Eval("id") %>" title="Details"><i class="fa fa-eye"></i></a>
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
