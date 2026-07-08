<%@ Page Language="C#" MasterPageFile="~/admin/admin.master" AutoEventWireup="true" CodeFile="edit-visiter.aspx.cs" Inherits="admin_edit_visiter" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Label ID="lbl_auto_id" hidden runat="server" Text=""></asp:Label>
    <asp:Label ID="lbl_advance_id" hidden runat="server" Text=""></asp:Label>

    <div class="alert" id="alert_container"></div>

    <section class="content">
        <div class="container-fluid">

            <div class="card card-teal">
                <div class="card-header">
                    <h3 class="card-title">Update Visiter</h3>
                </div>

                <div class="card-body">
                    <div class="row">

                        <div class="col-md-3" style="pointer-events: none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Visiter Name <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtname" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group" style="pointer-events: none;">
                                <label for="exampleInputPassword1">Mobile No. <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtmob" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>



                        <div class="col-md-3" style="pointer-events: none;">
                            <div class="form-group" style="pointer-events: none;">
                                <label for="exampleInputPassword1">Arrival Date <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtadate" TextMode="Date" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3" style="pointer-events: none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Arrival Time <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtatime" TextMode="Time" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Departure Date <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtdpdt" TextMode="Date" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Departure Time <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtdptime" TextMode="Time" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3" style="pointer-events: none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Night <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtnight" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3" style="pointer-events: none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">No of Person</label>
                                <asp:TextBox ID="txtnop" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">No. Of Adult</label>
                                <asp:TextBox ID="txtnoa" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">No. Of Child</label>
                                <asp:TextBox ID="txtnoc" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">No. Of Female</label>
                                <asp:TextBox ID="txtnof" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">No. Of Male</label>
                                <asp:TextBox ID="txtnom" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Age</label>
                                <asp:TextBox ID="txtage" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Gender</label>
                                <asp:DropDownList ID="dblgender" class="form-control" runat="server">
                                    <asp:ListItem>Please Select</asp:ListItem>
                                    <asp:ListItem>Male</asp:ListItem>
                                    <asp:ListItem>Female</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Email</label>
                                <asp:TextBox ID="txtemail" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Aadhar No <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtaadhar" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">PAN No</label>
                                <asp:TextBox ID="txtpan" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Came From</label>
                                <asp:TextBox ID="txtcame" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Going To</label>
                                <asp:TextBox ID="txtgoing" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Address Line 1</label>
                                <asp:TextBox ID="txtadd1" TextMode="MultiLine" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Address Line 2</label>
                                <asp:TextBox ID="txtadd2" TextMode="MultiLine" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                    </div>

                    <div class="card-footer">
                        <button type="button" id="btnsave" runat="server" class="btn btn-success" onserverclick="btnsave_ServerClick1">Update</button>
                    </div>

                </div>

            </div>
        </div>
    </section>

    <br />

</asp:Content>


