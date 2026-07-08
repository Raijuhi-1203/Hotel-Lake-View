<%@ Page Language="C#" MasterPageFile="~/admin/admin.master" AutoEventWireup="true" CodeFile="master-bill.aspx.cs" Inherits="admin_master_bill" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Label ID="lbl_auto_id" hidden runat="server" Text=""></asp:Label>
    <asp:Label ID="lbl_advance_id" hidden runat="server" Text=""></asp:Label>

    <div class="alert" id="alert_container"></div>

    <section class="content">
        <div class="container-fluid">

            <div class="card card-teal">
                <div class="card-header">
                    <h3 class="card-title">Final Bill</h3>
                </div>

                <div class="card-body">
                    <div class="row">

                        <div class="col-md-2" style="pointer-events: none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Customer Sno <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtcustsno" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group" style="pointer-events: none;">
                                <label for="exampleInputPassword1">Name <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtname" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Arrival Date<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtadate" TextMode="Date" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Arrival Time<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtatime" TextMode="Time" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Departure Date<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtdpdate" TextMode="Date" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Departure Time<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txdptime" TextMode="Time" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">GST<span style="color: red">&nbsp;*</span> </label>
                                <asp:DropDownList ID="dblgst" class="form-control" runat="server">
                                    <asp:ListItem>Please Select</asp:ListItem>
                                    <asp:ListItem>YES</asp:ListItem>
                                    <asp:ListItem>NO</asp:ListItem>
                                </asp:DropDownList>
                                <%--<asp:TextBox ID="txtgst" runat="server" class="form-control" placeholder=""></asp:TextBox>--%>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Grace<span style="color: red">&nbsp;*</span> </label>
                                <asp:DropDownList ID="dblgrace" class="form-control" runat="server">
                                    <asp:ListItem>Please Select</asp:ListItem>
                                    <asp:ListItem>YES</asp:ListItem>
                                    <asp:ListItem>NO</asp:ListItem>
                                </asp:DropDownList>
                                <%--<asp:TextBox ID="txtgrace" runat="server" class="form-control" placeholder=""></asp:TextBox>--%>
                            </div>
                        </div>

                    </div>

                    <div class="card-footer">
                        <button type="button" id="btnsave" runat="server" class="btn btn-success" onserverclick="btnsave_ServerClick">Proceed</button>
                    </div>

                </div>

            </div>

            <div class="card card-danger">
                <div class="card-header">
                </div>

                <div class="card-body">
                    <div class="row">

                        <div class="col-md-2" style="pointer-events: none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Total Night <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtngt" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group" style="pointer-events: none;">
                                <label for="exampleInputPassword1">Total Rent <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtrent" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group" style="pointer-events: none;">
                                <label for="exampleInputPassword1">Basic value <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtbasic" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2" style="pointer-events: none;">
                            <div class="form-group" style="pointer-events: none;">
                                <label for="exampleInputPassword1">CGST<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtcgst" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2" style="pointer-events: none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">SGST<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtsgst" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2" style="pointer-events: none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Grand Total<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtgtotal" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2" style="pointer-events: none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Total Advance<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtadvance" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2" style="pointer-events: none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Refund<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtrefund" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2" style="pointer-events: none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Due<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtdue" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">GSTINO</label>
                                <asp:TextBox ID="txtgstino" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Restona Amount</label>
                                <asp:TextBox ID="txtrestona" runat="server" class="form-control" placeholder="" AutoPostBack="true" OnTextChanged="txtrestona_TextChanged"></asp:TextBox>
                            </div>
                        </div>

                    </div>

                    <div class="card-footer">
                        <button type="button" id="btnsubmit" runat="server" class="btn btn-success" onserverclick="btnsubmit_ServerClick">Submit</button>
                        <button type="button" id="btnadvance" runat="server" class="btn btn-danger" onserverclick="btnadvance_ServerClick">Add Advance</button>
                        <button type="button" id="btnrefund" runat="server" class="btn btn-default" onserverclick="btnrefund_ServerClick">Refund</button>
                    </div>

                </div>
            </div>
        </div>
    </section>

    <br />

</asp:Content>
