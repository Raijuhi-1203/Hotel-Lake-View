<%@ Page Language="C#" MasterPageFile="~/admin/admin.master" AutoEventWireup="true" CodeFile="add-advance.aspx.cs" Inherits="admin_add_advance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Label ID="lbl_auto_id" hidden runat="server" Text=""></asp:Label>
    <asp:Label ID="lbl_advance_id" hidden runat="server" Text=""></asp:Label>

    <div class="alert" id="alert_container"></div>

    <section class="content">
        <div class="container-fluid">

            <div class="card card-teal">

                <div class="card-header">
                    <h3 class="card-title">Add Advance</h3>
                </div>

                <div class="card-body">
                    <div class="row">
                        
                        <div class="col-md-2" style="pointer-events:none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Room Type <span style="color: red">&nbsp;*</span> </label>
                                <asp:DropDownList ID="dblroomtype" AppendDataBoundItems="True" class="select2 form-control" data-live-search="true" runat="server">
                                </asp:DropDownList>
                            </div>
                        </div>
                        
                        <div class="col-md-2">
                            <div class="form-group" style="pointer-events:none;">
                                <label for="exampleInputPassword1">Room No. <span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtroomid" runat="server" class="form-control" hidden placeholder=""></asp:TextBox>
                                <asp:TextBox ID="txtroomno" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>
                        
                        <%--<div class="col-md-2" style="pointer-events:none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Prefrence<span style="color: red">&nbsp;*</span> </label>
                                <asp:DropDownList ID="dblprefrence" class="form-control" runat="server">
                                    <asp:ListItem>Please Select</asp:ListItem>
                                    <asp:ListItem>Single</asp:ListItem>
                                    <asp:ListItem>Double</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        --%>

                        <div class="col-md-2" style="pointer-events:none;">
                            <div class="form-group" style="pointer-events:none;">
                                <label for="exampleInputPassword1">Arrival Date<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtadate" TextMode="Date" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-md-2" style="pointer-events:none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Arrival Time<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtatime" TextMode="Time" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2" style="pointer-events:none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Mobile no.<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtmob" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2" style="pointer-events:none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Visiter Name<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtvname" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2" style="pointer-events:none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Night<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtnight" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2" style="pointer-events:none;">
                            <div class="form-group">
                                <label for="exampleInputPassword1">No of Person<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtnop" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Advance Date<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtadvdt" TextMode="Date" runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Payment Mode<span style="color: red">&nbsp;*</span> </label>
                                <asp:DropDownList ID="dlmode" class="form-control" runat="server">
                                    <asp:ListItem>Select Please</asp:ListItem>
                                    <asp:ListItem>Cash</asp:ListItem>
                                    <asp:ListItem>Bank</asp:ListItem>
                                    <asp:ListItem>Cheque</asp:ListItem>
                                    <asp:ListItem>Online</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        
                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Advance Amount<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtnamt"  runat="server" class="form-control" placeholder=""></asp:TextBox>
                            </div>
                        </div>
                        
                    </div>

                    <div class="card-footer">
                        <button type="button" id="btnsave" runat="server" class="btn btn-success" onserverclick="btnsave_ServerClick">Submit</button>
                    </div>

                </div>

            </div>
        </div>
    </section>

    <br />

</asp:Content>

