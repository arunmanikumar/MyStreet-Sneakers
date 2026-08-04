import axiosClient from "../api/axiosClient";


export async function testApi(){

    const response =
        await axiosClient.get("/test");

    return response.data;
}