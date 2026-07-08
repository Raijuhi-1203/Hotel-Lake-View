<%@ Page Language="C#" MasterPageFile="~/admin/admin.master" AutoEventWireup="true" CodeFile="hotel-booking.aspx.cs" Inherits="admin_hotel_booking" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Label ID="lbl_auto_id" hidden runat="server" Text=""></asp:Label>
    <asp:Label ID="lbl_advance_id" hidden runat="server" Text=""></asp:Label>

    <div class="alert" id="alert_container"></div>

    <section class="content">
        <div class="container-fluid">

            <b>
                <asp:Label runat="server" ForeColor="Black" Text="Free  Room List"></asp:Label>
            </b>
            <br />
            <br />

            <div class="row">

                <asp:Repeater ID="rptbinddata" runat="server" OnItemDataBound="rptbinddata_ItemDataBound" OnItemCommand="rptbinddata_ItemCommand">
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



            <div class="card card-teal">
                <div class="card-header">
                    <h3 class="card-title">Room Booking</h3>
                </div>

                <div class="card-body">
                    <div class="row">

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Room Type <span style="color: red">&nbsp;*</span> </label>
                                <asp:DropDownList ID="dblroomtype" AppendDataBoundItems="True" class="select2 form-control" data-live-search="true" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dblroomtype_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Room No. <span style="color: red">&nbsp;*</span> </label>
                                <asp:DropDownList ID="dblroom" AppendDataBoundItems="True" class="select2 form-control" data-live-search="true" runat="server">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Prefrence<span style="color: red">&nbsp;*</span> </label>
                                <asp:DropDownList ID="dblprefrence" class="form-control" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dblprefrence_SelectedIndexChanged">
                                    <asp:ListItem>Please Select</asp:ListItem>
                                    <asp:ListItem>Single</asp:ListItem>
                                    <asp:ListItem>Double</asp:ListItem>
                                    <asp:ListItem>Triple</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Arrival Date<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtadate" TextMode="Date" runat="server" class="form-control" ></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Arrival Time<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtatime" TextMode="Time" runat="server" class="form-control" ></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Mobile no.<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtmob" runat="server" class="form-control" ></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Visiter Name<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtvname" runat="server" class="form-control" ></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Night<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtnight" runat="server" class="form-control"  AutoPostBack="true" OnTextChanged="txtnight_TextChanged"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">No of Person<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtnop" runat="server" class="form-control" ></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Advance Date<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtadvdt" TextMode="Date" runat="server" class="form-control" ></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Payment Mode<span style="color: red">&nbsp;*</span> </label>
                                <asp:DropDownList ID="dlmode" class="form-control" runat="server">
                                    <asp:ListItem>Cash</asp:ListItem>
                                    <asp:ListItem>Bank</asp:ListItem>
                                    <asp:ListItem>Cheque</asp:ListItem>
                                    <asp:ListItem>Online</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Rate<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtrate" runat="server" class="form-control"   AutoPostBack="true" OnTextChanged="txtrate_TextChanged"></asp:TextBox>
                            </div>
                        </div>

                      
                                <div class="col-md-2">
                                    <div class="form-group">
                                        <label for="exampleInputPassword1">Discount (in ₹)<span style="color: red">&nbsp;*</span> </label>
                                        <asp:TextBox ID="txtdis" runat="server" class="form-control"  AutoPostBack="true" OnTextChanged="txtdis_TextChanged"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-2">
                                    <div class="form-group">
                                        <label for="exampleInputPassword1">Net Rate<span style="color: red">&nbsp;*</span> </label>
                                        <asp:TextBox ID="txtnetrate" runat="server" class="form-control" ></asp:TextBox>
                                    </div>
                                </div>


                                <div class="col-md-2">
                                    <div class="form-group">
                                        <label for="exampleInputPassword1">Total<span style="color: red">&nbsp;*</span> </label>
                                        <asp:TextBox ID="txtotal" runat="server" class="form-control" ></asp:TextBox>
                                    </div>
                                </div>

                            

                        <div class="col-md-2">
                            <div class="form-group">
                                <label for="exampleInputPassword1">Advance Amount<span style="color: red">&nbsp;*</span> </label>
                                <asp:TextBox ID="txtnamt" runat="server" class="form-control" ></asp:TextBox>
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
