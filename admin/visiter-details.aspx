<%@ Page Language="C#" MasterPageFile="~/admin/admin.master" AutoEventWireup="true" CodeFile="visiter-details.aspx.cs" Inherits="admin_visiter_details" %>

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

    <section class="content">
        <div class="container-fluid">

            <div class="row">

                <div class="col-md-3">

                    <div class="card card-primary card-outline">
                        <div class="card-body box-profile">

                            <div class="text-center">
                                <img id="photo" runat="server" src="assets/woman.png" class="profile-user-img img-fluid img-circle" style="padding: 10px;" />
                            </div>

                            <h3 class="profile-username text-center">
                                <asp:Label ID="lbl_name" runat="server" Text=""></asp:Label><br />

                            </h3>

                            <p class="text-muted text-center">
                                <asp:Label ID="lbl_is_active" runat="server" Font-Bold="true" Text=""></asp:Label>
                            </p>
                            
                            <p class="text-muted text-center">
                                <asp:Label ID="lbl_mob1" runat="server" Font-Bold="true" Text=""></asp:Label>
                            </p>
                            
                            <p class="text-muted text-center">
                                <asp:Label ID="lbl_gender1" runat="server" Font-Bold="true" Text=""></asp:Label>
                            </p>

                            <a href="edit-visiter.aspx?ref=<%= Request.QueryString[0] %>" class="btn btn-primary btn-block">Edit</a>

                        </div>
                    </div>


                </div>

                <div class="col-md-9">
                    <div class="card">
                        <div class="card-body">

                            <div class="row">

                                <div class="col-md-12">
                                    <h5>More Info
                                    </h5>
                                    <hr />
                                </div>

                                <div class="col-md-4 col-sm-12 col-xs-12">
                                    <div class="form-group">
                                        <label for="exampleInputEmail1" style="font-weight: 600">Arrival Date</label><br />
                                        <asp:Label ID="lbl_tanker_no" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>

                                <div class="col-md-4 col-sm-12 col-xs-12">
                                    <div class="form-group">
                                        <label for="exampleInputEmail1" style="font-weight: 600">Arrival Time</label><br />
                                        <asp:Label ID="lbl_atime" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>

                                <div class="col-md-4 col-sm-12 col-xs-12">
                                    <div class="form-group">
                                        <label for="exampleInputEmail1" style="font-weight: 600">Departure Date</label><br />
                                        <asp:Label ID="lbl_capacity" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>

                                <div class="col-md-4 col-sm-12 col-xs-12">
                                    <div class="form-group">
                                        <label for="exampleInputEmail1" style="font-weight: 600">Departure Time</label><br />
                                        <asp:Label ID="lbl_dtime" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>

                                <div class="col-md-4 col-sm-12 col-xs-12">
                                    <div class="form-group">
                                        <label for="exampleInputEmail1" style="font-weight: 600">Night</label><br />
                                        <asp:Label ID="lbl_remark" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>

                                <div class="col-md-4 col-sm-12 col-xs-12">
                                    <div class="form-group">
                                        <label for="exampleInputEmail1" style="font-weight: 600">Adult</label><br />
                                        <asp:Label ID="lbl_adult" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>

                                <div class="col-md-4 col-sm-12 col-xs-12">
                                    <div class="form-group">
                                        <label for="exampleInputEmail1" style="font-weight: 600">Child</label><br />
                                        <asp:Label ID="lbl_child" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>

                                <div class="col-md-4 col-sm-12 col-xs-12">
                                    <div class="form-group">
                                        <label for="exampleInputEmail1" style="font-weight: 600">Email</label><br />
                                        <asp:Label ID="lbl_mail" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>

                                <div class="col-md-4 col-sm-12 col-xs-12">
                                    <div class="form-group">
                                        <label for="exampleInputEmail1" style="font-weight: 600">Aadhar No.</label><br />
                                        <asp:Label ID="lbl_aadhar" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>

                                <div class="col-md-4 col-sm-12 col-xs-12">
                                    <div class="form-group">
                                        <label for="exampleInputEmail1" style="font-weight: 600">PAN</label><br />
                                        <asp:Label ID="lbl_pan" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>

                                <div class="col-md-4 col-sm-12 col-xs-12">
                                    <div class="form-group">
                                        <label for="exampleInputEmail1" style="font-weight: 600">Address</label><br />
                                        <asp:Label ID="lbl_add" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>

               
            </div>
        </div>
    </section>

    <br />

    <section class="content">
    <div class="container-fluid">

        <div class="card card-danger">

            <div class="card-header">
                <h3 class="card-title">Advance Payment List</h3>
            </div>

            <div class="card-body">

                <div class="row">

                    <div class="col-md-12">

                        <div class="table-responsive">

                            <asp:GridView ID="grdproducts" AutoGenerateColumns="false" ShowHeader="true" ShowFooter="False" class="table table-bordered table-striped gvv" runat="server" CellPadding="15" AllowPaging="True" OnPageIndexChanging="grdproducts_PageIndexChanging" PageSize="30" AllowSorting="True" PagerSettings-Position="Bottom" OnRowDataBound="grdproducts_RowDataBound">
                                <Columns>
                                    
                                <asp:TemplateField HeaderText="Receipt no.">
                                    <ItemTemplate>
                                        <asp:Label ID="txtrole" runat="server" Text='<%# Eval("sno") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Room No.">
                                    <ItemTemplate>
                                        <asp:Label ID="txtrole" runat="server" Text='<%# Eval("room") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>



                                <asp:TemplateField HeaderText="Date">
                                    <ItemTemplate>
                                        <asp:Label ID="txtrole" runat="server" Text='<%# Eval("advance_date") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>



                                <asp:TemplateField HeaderText="Amount">
                                    <ItemTemplate>
                                        <asp:Label ID="txtrole" runat="server" Text='<%# Eval("advance_amount") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>



                                <asp:TemplateField HeaderText="Mode">
                                    <ItemTemplate>
                                        <asp:Label ID="txtrole" runat="server" Text='<%# Eval("payment_mode") %>'></asp:Label>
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

</asp:Content>

